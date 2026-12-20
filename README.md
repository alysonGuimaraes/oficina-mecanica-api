# oficina-mecanica-api

API para gestão de uma oficina mecânica: clientes, veículos, serviços, peças (materiais) e ordens de serviço, com controle de estoque e aprovação de orçamento pelo cliente.

Esta fase evolui a aplicação para uma arquitetura containerizada, implantada em Kubernetes (GKE), com infraestrutura provisionada por Terraform e entrega automatizada por GitHub Actions.

## Repositórios do projeto

O projeto é dividido em quatro repositórios:

| Repositório | Conteúdo |
|---|---|
| [oficina-mecanica-api](https://github.com/alysonGuimaraes/oficina-mecanica-api) | Código da API, Dockerfile da aplicação e manifestos Kubernetes da aplicação (`k8s/`) |
| [oficina-mecanica-infra](https://github.com/alysonGuimaraes/oficina-mecanica-infra) | Terraform da rede, do GKE, do Artifact Registry, do Cloud SQL, do Gateway e do Cloud Armor |
| [oficina-mecanica-db](https://github.com/alysonGuimaraes/oficina-mecanica-db) | Migrations em SQL, seeds, usuários do banco e imagem PostgreSQL local para testes |
| [oficina-mecanica-serverless](https://github.com/alysonGuimaraes/oficina-mecanica-serverless) | Funções serverless: autenticação de cliente por CPF e notificações, previstas para a fase 4 |

A infraestrutura e o banco não ficam mais nesta API: `infra/` e as migrations em C# foram removidos, e o schema é aplicado pelo repositório de banco.

## Arquitetura de código

O código segue **Domain-Driven Design** com **Clean Architecture**: o domínio não depende de nenhum framework, as regras ficam nos casos de uso, e a infraestrutura implementa as interfaces definidas pelo domínio.

### Estrutura de pastas

```
src/
├── AutoGarage.Domain/                   # entidades, value objects, máquina de estados e interfaces de repositório
├── AutoGarage.Application/              # casos de uso, validadores e serviços de aplicação
├── AutoGarage.Infrastructure/           # EF Core (Npgsql), geração de token JWT
├── AutoGarage.Api/                      # controllers, autenticação, tratamento de erros e Program.cs
└── Shared/AutoGarage.Communication/     # requests e responses HTTP
tests/                                   # testes unitários (Domain e Application) e de integração
```

### Dependências

`Domain` ← `Application` ← `Infrastructure`. A `Api` monta tudo na injeção de dependências. O `Domain` não importa nenhum pacote de framework.

### Padrões

- **Repository**: a interface fica no Domain, a implementação em Infrastructure.
- **Use case**: uma classe por caso de uso, com validação (FluentValidation) antes das regras de negócio.
- **Value objects e entidades** com regras de validação próprias.
- **Máquina de estados** para o ciclo de vida das ordens de serviço.
- **Erros de domínio** convertidos em respostas Problem Details.

### Componentes da aplicação

- **API (ASP.NET Core, .NET 10)**: autenticação JWT Bearer. Login, health check e acompanhamento público são anônimos; o restante exige token.
- **Application**: casos de uso e validadores, sem dependência de infraestrutura.
- **Domain**: entidades, máquina de estados das ordens de serviço, regras de orçamento e de estoque.
- **Infrastructure**: persistência e geração de token. O schema vem do repositório `oficina-mecanica-db`.

### Documentação de código

- [Arquitetura](docs/arquitetura/README.md): camadas, regras de dependência, padrões e fluxo de uma requisição.
- [Modelo de dados](docs/arquitetura/modelo-de-dados.md): tabelas, colunas e regras do schema.
- [Linguagem ubíqua](docs/arquitetura/linguagem-ubiqua.md): glossário do negócio e estados da ordem de serviço.
- [Princípios de código](docs/principios-de-codigo/Principios-de-Codigo.md): DDD, DRY, KISS, Clean Code e SOLID.
- [Value objects e entidades](docs/principios-de-codigo/ValueObjects-e-Entidades.md).
- [Tratamento de erros](docs/principios-de-codigo/ExceptionHandler-ProblemDetails.md).

## Arquitetura de infraestrutura

```mermaid
flowchart LR
    Cliente[Cliente / Postman] -->|HTTP| LB[Service LoadBalancer :80]
    Func[Funcionários] -->|HTTP + JWT| LB
    LB --> Pods[Deployment autogarage-api<br/>1 a 3 réplicas via HPA]
    Pods -->|IP privado, VPC| SQL[(Cloud SQL<br/>PostgreSQL 15)]
    CM[ConfigMap<br/>valores não sensíveis] -.-> Pods
    SEC[Secret<br/>conexão, chave JWT, pepper, API key do Brevo] -.-> Pods

    subgraph GCP
        subgraph VPC
            subgraph GKE[Cluster GKE, nós privados]
                Pods
            end
            SQL
        end
        AR[Artifact Registry<br/>imagens Docker]
    end

    GH[GitHub Actions] -->|build, testes, push| AR
    GH -->|kubectl apply -k| GKE
    GH -->|terraform| GCP
```

### Infraestrutura provisionada (Terraform, repositório `oficina-mecanica-infra`)

| Recurso | Função |
|---|---|
| VPC, sub-rede pública e privada, Cloud Router e Cloud NAT | Rede isolada, com saída para a internet pelos nós privados |
| Conexão de peering (Service Networking) | Acesso privado ao Cloud SQL |
| Cloud SQL (PostgreSQL 15, IP privado, backups com PITR) | Banco de dados da aplicação |
| Artifact Registry (Docker) | Armazenamento das imagens |
| GKE (cluster com nós privados, node pool com autoescala até 3 nós) | Execução da aplicação |
| Gateway API (IP estático e certificado gerenciado) | Entrada HTTPS da aplicação |
| Cloud Armor (`autogarage-api-rate-limit`) | Limite de 10 requisições por minuto por IP |

O estado do Terraform fica em um bucket GCS, com um prefixo por repositório. A documentação detalhada está em [docs/ci-cd/infra-workflow.md](docs/ci-cd/infra-workflow.md).

### Kubernetes (pasta `k8s/`)

- **Deployment** `autogarage-api-deployment`: porta 8080, probes de readiness e liveness em `/health`, execução sem root e com sistema de arquivos somente leitura.
- **Service** `autogarage-api-service` do tipo LoadBalancer, porta 80 para 8080. A exposição pelo Gateway (`HTTPRoute`) entra na fase 4.
- **HPA** `autogarage-api-hpa`: de 1 a 3 réplicas, escalando por CPU e memória (80%).
- **PodDisruptionBudget** `autogarage-api-pdb`: no máximo 1 pod indisponível por vez, para que a drenagem de nós não derrube todas as réplicas.
- **ConfigMap** `autogarage-api-config` com valores não sensíveis, e **Secret** `autogarage-api-secrets` com a conexão com o banco (usuário da aplicação, com a senha lida do Secret Manager), a chave JWT, o pepper das senhas e a API key do Brevo (envio de e-mails). Ambos são gerados pelo pipeline de release, e nenhum deles é commitado.

### Fluxo de deploy

1. **Infraestrutura** (repositório `oficina-mecanica-infra`, `infra.yml`, manual): `apply` cria os recursos da tabela acima.
2. **Banco** (repositório `oficina-mecanica-db`, `db.yml`, manual): `apply` cria o banco, os usuários, as senhas no Secret Manager e aplica o schema. Deve rodar antes do release.
3. **CI** (`ci.yml`, em push para `main` e em pull requests): formatação, build, testes e análise do SonarCloud.
4. **Release** (`release.yml`, ao criar uma tag `v*`): verifica se a imagem já existe, faz build e testes, publica a imagem no Artifact Registry, gera o ConfigMap e o Secret, lendo a senha do usuário da aplicação no Secret Manager, e aplica os manifestos no GKE. O job de deploy exige aprovação no ambiente `production`.

Na destruição do ambiente de estudo, o banco é destruído antes da infraestrutura.

Detalhes em [docs/ci-cd](docs/ci-cd/README.md).

Documentação detalhada: [Terraform](docs/infraestrutura/terraform.md), com os recursos, o motivo de cada um e como aplicar manualmente; e [Kubernetes](docs/infraestrutura/kubernetes.md), com a separação entre base e overlay, a configuração e como aplicar.

## Execução local

O `docker-compose.yml` sobe um ambiente de testes efêmero, com PostgreSQL e a API:

```bash
docker compose up --build -d
curl http://localhost:7169/health
```

- **Banco:** a imagem do PostgreSQL é construída a partir do repositório `oficina-mecanica-db` (pela URL do GitHub, branch `main`). Na primeira inicialização, ela aplica o schema e os dados de teste. A API não cria o schema.
- **Outra branch ou cópia local do banco:** defina `DB_REPO_CONTEXT`, por exemplo `DB_REPO_CONTEXT=https://github.com/alysonGuimaraes/oficina-mecanica-db.git#feat/local-seed-initdb` ou `DB_REPO_CONTEXT=../oficina-mecanica-db`.
- **Login:** o administrador de teste é `admin@autogarage.local`. As credenciais de teste ficam no `docker-compose.yml`, no serviço `db`.

A API fica em `http://localhost:7169`, e a documentação interativa (Scalar) em `http://localhost:7169/scalar`. Os dados ficam em `tmpfs` e somem com `docker compose down`. O ambiente já vem com clientes, veículos, ordens de serviço e funcionários de teste.

## Testes

Os testes automatizados rodam com:

```bash
dotnet test src/AutoGarage.slnx
```

Para testar a API manualmente, com a collection do Postman, os logins de teste e os exemplos de chamadas, siga [docs/como-testar/README.md](docs/como-testar/README.md).

## Segurança

O relatório de vulnerabilidades fica em [docs/seguranca](docs/seguranca/README.md). Ele é gerado automaticamente pelo workflow `security-report.yml` a cada push na `main` e reúne três fontes: as dependências NuGet, a imagem Docker e a configuração (Dockerfile, Kubernetes e Terraform), estas duas últimas analisadas pelo Trivy. O relatório não bloqueia o pipeline; os achados precisam de avaliação.
