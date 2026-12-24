# Infrastructure Workflow

Repositório: `oficina-mecanica-infra`. Arquivo: `.github/workflows/infra.yml`

## Objetivo

Provisionar ou destruir toda a stack GCP necessária para rodar o **AutoGarage**: rede, GKE, Artifact Registry, Cloud SQL, Gateway e Cloud Armor. É 100% **manual** (`workflow_dispatch`), voltado para estudo, em um modelo efêmero: o ambiente é criado para testes e destruído em seguida, para evitar custo.

O banco (usuários, senhas e schema) não faz parte deste workflow. Ele é aplicado pelo workflow `db.yml`, do repositório `oficina-mecanica-db`.

## Ordem de execução

- **Criar:** `infra.yml` (`apply`) → `db.yml` (`apply`) → release da API (tag `v*`).
- **Destruir:** `db.yml` (`destroy`) → `infra.yml` (`destroy`). O banco existe dentro da instância do Cloud SQL, que a infra remove, então ele deve ser destruído antes.

## Trigger

```yaml
on:
  workflow_dispatch:
    inputs:
      action:
        description: "Terraform action to run"
        type: choice
        options:
          - apply
          - destroy
        default: apply
        required: true
```

## Permissões

```yaml
permissions:
  contents: read
  id-token: write
```

- `contents: read`: checkout do repositório.
- `id-token: write`: necessário para autenticação via **Workload Identity Federation**.

## Concorrência

```yaml
concurrency:
  group: infrastructure
  cancel-in-progress: false
```

Garante **apenas uma execução por vez**. Nunca cancela operações em andamento, para evitar corrupção do estado do Terraform.

## Variáveis de Ambiente

```yaml
env:
  TF_IN_AUTOMATION: "true"
  TF_VAR_project_id: ${{ secrets.GCP_PROJECT_ID }}
  TF_VAR_db_password: ${{ secrets.DB_PASSWORD }}
  TF_VAR_region: ${{ vars.GCP_REGION }}
```

Passa variáveis diretamente para o Terraform via `TF_VAR_*`. `DB_PASSWORD` define a senha do usuário administrador do Cloud SQL (`autogarage_admin`), criado pela infra. A aplicação não usa esse usuário.

## Job 1: `terraform`

Roda em `ubuntu-latest`, na raiz do repositório. O state fica no bucket `autogarage-tfstate-production`, com prefixo `terraform/infra`.

### Steps

| Step | Ação | Quando | Descrição |
|---|---|---|---|
| **Checkout** | `actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1` | sempre | Clona o repositório. |
| **Authenticate to Google Cloud** | `google-github-actions/auth@7c6bc770dae815cd3e89ee6cdf493a5fab2cc093` | sempre | Autentica via WIF com `GCP_WORKLOAD_IDENTITY_PROVIDER` e `GCP_SERVICE_ACCOUNT`. |
| **Setup Terraform** | `hashicorp/setup-terraform@dfe3c3f87815947d99a8997f908cb6525fc44e9e` | sempre | Instala Terraform `1.16.4`. |
| **Terraform Init** | `terraform init -input=false` | sempre | Inicializa backend e providers. |
| **Terraform Validate** | `terraform validate` | sempre | Valida a configuração. |
| **Terraform Apply** | `terraform plan -out=tfplan` e `terraform apply -auto-approve tfplan` | `apply` | Cria ou atualiza a infraestrutura. |
| **Check cluster exists** | `gcloud container clusters describe` | `destroy` | Verifica se o cluster existe, para decidir se há Gateway a remover. |
| **Get GKE credentials** | `google-github-actions/get-gke-credentials@3da1e46a907576cefaa90c484278bb5b259dd395` | `destroy`, se o cluster existir | Configura o `kubeconfig` e instala o `gke-gcloud-auth-plugin`, necessário ao `kubectl` no runner. |
| **Remove shared Gateway** | `kubectl delete -f k8s/shared/ --ignore-not-found --wait=true --timeout=10m` | `destroy`, se o cluster existir | Remove o Gateway antes da destruição da rede. O load balancer criado pelo Gateway impede a remoção da VPC. |
| **Terraform Destroy** | `terraform destroy -auto-approve` | `destroy` | Destrói toda a infraestrutura. |

## Job 2: `configure-cluster`

Depende de `terraform` e **executa apenas em `apply`**. Nome exibido: *Check cluster nodes*.

Roda em `ubuntu-latest` com env:

```yaml
env:
  REGION: ${{ vars.GCP_REGION }}
  CLUSTER: autogarage-k8s-cluster
```

### Steps

| Step | Ação | Descrição |
|---|---|---|
| **Checkout** | `actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1` | Clona o repositório. |
| **Authenticate to Google Cloud** | `google-github-actions/auth@7c6bc770dae815cd3e89ee6cdf493a5fab2cc093` | Autentica no GCP. |
| **Get GKE credentials** | `google-github-actions/get-gke-credentials@3da1e46a907576cefaa90c484278bb5b259dd395` | Configura o `kubeconfig` para acessar o cluster. |
| **Wait for nodes to be ready** | `kubectl wait --for=condition=Ready nodes --all --timeout=5m` | Aguarda os nós do GKE ficarem prontos. |
| **Apply shared Gateway** | `kubectl apply -f k8s/shared/` | Aplica o Gateway (`k8s/shared/gateway.yaml`), que usa o IP estático e o certificado criados pelo Terraform. |

## Recursos criados

- VPC, sub-redes, Cloud Router e Cloud NAT.
- Peering de Service Networking para o Cloud SQL.
- Cloud SQL (PostgreSQL 15, IP privado, backups com PITR), com o usuário administrador `autogarage_admin`.
- Artifact Registry (Docker).
- Cluster GKE regional, com nós privados e node pool com autoescala até 3 nós.
- IP estático global e certificado gerenciado para o Gateway, e a política do Cloud Armor (`autogarage-api-rate-limit`).

## Quando usar

- **Criar o ambiente:** `apply`, seguido do `db.yml` (`apply`) e do release da API.
- **Destruir o ambiente:** `db.yml` (`destroy`) e depois `infra.yml` (`destroy`). Depois de cada um, confira com `gcloud` que não sobrou recurso com custo.

## Pontos Importantes

- **Manual:** não roda automaticamente. Evita custos acidentais.
- **Estado Terraform:** remoto, no bucket GCS, com um prefixo por repositório (`terraform/infra` e `terraform/db`).
- **Idempotente:** `terraform plan` e `apply` garantem a configuração desejada.
- **Segredos:** o Terraform de infra cria as chaves JWT (`autogarage-jwt-employee-key` e `autogarage-jwt-customer-key`) e o pepper das senhas (`autogarage-password-pepper`) no Secret Manager e dá à conta de serviço do pipeline o papel de leitura nelas. Os segredos do banco (senhas dos usuários `autogarage_app`, `autogarage_customer_auth` e `autogarage_employee_auth`) são criados pelo repositório `oficina-mecanica-db`. O release lê a senha do usuário da aplicação e as chaves JWT com `gcloud secrets versions access`.
- **Aprovação segura:** `cancel-in-progress: false` garante que a operação termine por completo.
