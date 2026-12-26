title: Release Workflow
descricao: Build, publicação, deploy e monitoramento no GKE com versionamento por tag

Arquivo: `.github/workflows/release.yml`

## Objetivo

Validar, construir, publicar e deployar a imagem **Docker** da API no **Google Kubernetes Engine (GKE)**. O workflow garante que apenas imagens com tag versão (`v*`) sejam deployadas e que o deploy seja **gated** por aprovação manual.

## Trigger

```yaml
on:
  push:
    tags:
      - "v*"
  workflow_dispatch:
    inputs:
      tag:
        description: "Tag to build and deploy (e.g. v0.1.0)"
        required: true
```

- **Push de tag:** Ideal para releases formais.
- **Workflow dispatch:** Permite re-deployar/reverter para uma tag específica (útil para rollback).

## Permissões

```yaml
permissions:
  contents: read
  id-token: write
```

## Concorrência

```yaml
concurrency:
  group: release-${{ github.event.inputs.tag || github.ref_name }}
  cancel-in-progress: false
```

Impede deploys simultâneos da mesma tag/versão. `cancel-in-progress: false` garante conclusão do deploy em andamento.

## Variáveis de Ambiente

```yaml
env:
  REGION: ${{ vars.GCP_REGION }}
  CLUSTER: autogarage-k8s-cluster
  REPO: autogarage-api-repo
  IMAGE_NAME: autogarage-api
  OVERLAY: k8s/overlays/production
  SOLUTION: src/AutoGarage.slnx
  IMAGE_TAG: ${{ github.event.inputs.tag || github.ref_name }}
  REF: ${{ github.event.inputs.tag || github.ref }}
```

| Variável | Descrição |
|---|---|
| `IMAGE_TAG` | Tag da imagem (ex: `v0.1.0`) |
| `REF` | Ref Git a ser utilizado no checkout (tag ou branch) |
| `OVERLAY` | Caminho do overlay Kustomize para produção |
| `REPO` | Repositório do Artifact Registry |

## Jobs

### Job 1: `check`

**Objetivo:** Verificar se a imagem já existe no **Artifact Registry**. Se já existir, pula `build` e `push` (imagens são tratadas como **imutáveis**).

Roda em `ubuntu-latest`.

#### Steps

| Step | Ação | Descrição |
|---|---|---|
| **Authenticate to Google Cloud** | `google-github-actions/auth@7c6bc770dae815cd3e87ee6cdf493a5fab2cc093` | Autentica via WIF. |
| **Setup gcloud** | `google-github-actions/setup-gcloud@aa5489c8933f4cc7a4f7d45035b3b1440c9c10db` | Instala/configura gcloud CLI. |
| **Resolve image URI** | Script | Monta URI: `$REGION-docker.pkg.dev/$GCP_PROJECT_ID/$REPO/$IMAGE_NAME:$IMAGE_TAG`. |
| **Check if the image already exists** | `gcloud artifacts docker images describe` | Se retornar sucesso, `image_exists=true`. Senão `false`. |
| **Summary** | Script | Adiciona resumo ao GitHub Step Summary. |

#### Output

```yaml
outputs:
  image_exists: ${{ steps.image_exists.outputs.image_exists }}
```

### Job 2: `build`

**Objetivo:** Validar e construir a imagem Docker caso não exista no Artifact Registry.

Roda em `ubuntu-latest`. **Apenas se** `needs.check.outputs.image_exists != 'true'`.

#### Steps

| Step | Ação | Descrição |
|---|---|---|
| **Checkout** | `actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1` | Clona no ref alvo (`REF`). |
| **Setup .NET** | `actions/setup-dotnet@a98b56852c35b8e3190ac28c8c2271da59106c68` | Instala .NET `10.0.x`. |
| **Restore** | `dotnet restore "$SOLUTION"` | Restaura dependências. |
| **Format check** | `dottag: dotnet format "$SOLUTION" --verify-no-changes --severity warn` | Verifica formatação. |
| **Build** | `dotnet build "$SOLUTION" --no-restore -c Release` | Compila. |
| **Test** | `dotnet test "$SOLUTION" --no-build - c Release` | Executa testes. |
| **Build container image** | `docker build -t "$IMAGE_URI" .` | Cria imagem Docker (a partir do `Dockerfile` na raiz). |
| **Save image** | `docker save "$IMAGE_URI" -o image.tar` | Salva imagem como artefato `.tar`. |
| **Upload image artifact** | `actions/upload-artifact@cf430e030ddbb5b0abf93d22962f4752f3646cd9` | Upload por 1 day de `image.tar`.

### Job 3: `push`

**Objetivo:** Carregar e publicar imagem ao **Artifact Registry**.

Roda em `ubuntu-latest`. **Necessário:** `check` e `build`. **Apenas se** `needs.check.outputs.image_exists != 'true'`.

#### Steps

| Step | Ação | Descrição |
|---|---|---|
| **Download image artifact** | `actions/download-artifact@d3f86a106a0bac45b974a628896c90dbdf5c8093` | Baixa `image.tar` do build. |
| **Authenticate to Google Cloud** | `google-github-actions/auth@7c6bc770dae815cd3e87ee6cdf493a2p093v` | Autentica. |
| **Setup gcloud** | `google-github-actions/setup-gcloud@aa5489c8933f4cc7a4f7d45035b3b1440c9c10db` | Configura CLI. |
| **Configure Docker for Artifact Registry** | `gcloud auth configure-docker "$REGION-docker.pkg.dev" --quiet` | Configura docker para push. |
| **Load and push image** | `docker load -i image.tar` & `docker push "$IMAGE_URI"` | Carrega e envia imagem. 

### Job 4: `deploy`

**Objetivo:** Deployar a imagem no GKE usando **Kustomize**. **Gated** pelo environment `production` (requer aprovação manual).

Roda em `ubuntu-latest`. **Dependente de:** `check`, `build`, `push`. 
**Condição:** `if: always() && (needs.check.outputs.image_exists == 'true' || needs.push.result == 'success')`

Ou seja, deploya mesmo se a image já existia (via `dispatch` ou reutilização).

#### Steps

| Step | Ação | Descrição |
|---|---|---|
| **Checkout** | `actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1` | Clona ref alvo. |
| **Authenticate to Google Cloud** | `google-github-actions/auth@7c6bc770dae815cd3e87ee6cdf493a2p093v` | Autentica. |
| **Get GKE credentials** | `google-github-actions/get-gke-credentials@3da1e46a907576cefaa90c484278bb5b259dd395` | Configura kubeconfig. |
| **Write runtime config** | Script `bash` | Lê o IP privado do Cloud SQL (`gcloud sql instances describe --project`) e escreve dois arquivos no overlay. `runtime-config.env` (ConfigMap `autogarage-api-config`): o conteúdo de `secrets.RUNTIME_CONFIG`, `Settings__Auth__ExpiresInMinutes` (de `vars.JWT_EXPIRES_IN_MINUTES`), `Settings__Auth__EmployeeIssuer` (URL da função `auth-employee`, lida com `gcloud functions describe --gen2`) e `Settings__Auth__CustomerIssuer` (URL da função `auth-customer`, lida com `gcloud functions describe --gen2`), `Settings__Brevo__Enabled` (de `vars.BREVO_ENABLED`, padrão `false`), `Settings__Brevo__FromEmail` (de `vars.EMAIL_SENDER_FROM_EMAIL`) e `Settings__Brevo__FromName=AutoGarage`. `secret.env` (Secret `autogarage-api-secrets`): `ConnectionStrings__DefaultConnection` (com `secrets.DB_PASSWORD`), `Settings__Auth__EmployeeKey` e `Settings__Auth__CustomerKey` (lidos do Secret Manager, `autogarage-jwt-employee-key` e `autogarage-jwt-customer-key`, na versão `latest`), `Settings__Password__AdditionalKey` (lido do Secret Manager, `autogarage-password-pepper`) e `Settings__BootstrapAdmin__*` (de `secrets.BOOTSTRAP_ADMIN_EMAIL` e `secrets.BOOTSTRAP_ADMIN_PASSWORD`), `Settings__Brevo__ApiKey` (de `secrets.EMAIL_SENDER_API_KEY`). Falha se algum valor estiver vazio ou inválido (a chave e o remetente do Brevo só são obrigatórios com `BREVO_ENABLED=true`; as duas chaves JWT do Secret Manager são obrigatórias, e a função `auth-customer` precisa estar implantada), ou se `RUNTIME_CONFIG` já tiver chaves reservadas (`ConnectionStrings__*`, `Settings__Auth__*`, `Settings__Password__*`, `Settings__BootstrapAdmin__*`, `Settings__TestData__*` ou `Settings__Brevo__*`). Dados de teste nunca podem ser ativados em produção por essa via. |
| **Pin image in the overlay** | Script `bash` (heredoc) | Acrescenta ao `kustomization.yaml` do overlay um bloco `images:` com `newName` e `newTag` da imagem. Não baixa binário: o `kubectl apply -k` usa o kustomize embutido. |
| **Deploy** | `kubectl apply -k "$OVERLAY"` & `kubectl rollout status deployment/autogarage-api-deployment --timeout=180s` | Aplica manifestos Kustomize e aguarda rollout completo. |
| **Debug rollout failure** | *se falha* | Coleta pods, deployment, events e logs da aplicação. Útil for debugging. 

## Fluxo Resumido

1. **Check** → Verifica imagem no Artifact Registry
2. **Build** (se não existe) → Valida, testa, builda imagem, salva artefato
3. **Push** (se não existe) → Carrega artefato e publica
4. **Deploy** → Atualiza overlay, aplica, aguarda rollout, **necessita aprovação manual** no environment `production`

## Pontos Importantes

- **Imagens imutáveis:** Nunca reescreve imagem existente. Usa tag como histórico.
- **Approval gate:** `environment: production` força aprovação manual antes de aplicar em GKE.
- **Kustomize:** Gerenciamento de manifests com overlays (`k8s/overlays/production`).
- **Configuração e segredos:** `runtime-config.env` vira o ConfigMap `autogarage-api-config` (valores não sensíveis). `secret.env` vira o Secret `autogarage-api-secrets` (conexão com o banco, chave JWT, pepper das senhas e credenciais do admin inicial e API key do Brevo), montado no Deployment com `secretRef`. O `secret.env` é gerado no runner e está no `.gitignore`. Observação: o Secret do Kubernetes é codificado em base64; o GKE criptografa o etcd em repouso.
- **Primeiro acesso (admin):** na subida, a API cria um funcionário `Admin` com o e-mail e a senha dos secrets `BOOTSTRAP_ADMIN_EMAIL` e `BOOTSTRAP_ADMIN_PASSWORD`. Ele é um funcionário `ATTENDANT`, com o mesmo acesso dos demais, porque o domínio não tem papel de administrador. A criação só acontece se o e-mail ainda não existir: deploys seguintes não alteram a senha. Para trocar a senha depois do primeiro acesso, use o próprio sistema, não o secret.
- **Rollback:** Com `workflow_dispatch` e tag existente, pode re-deployar tag antiga sem build/push.
- **Debug embutido:** Em caso de falha, coleta logs e eventos do cluster para facilitar investigação.
- **WIF & menores privilégios:** Uso de Workload Identity Federation e `permissions` restritas.
