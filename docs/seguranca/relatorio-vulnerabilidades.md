# Relatório de vulnerabilidades

- Gerado em: 2026-12-12 16:34 UTC
- Commit analisado: `8d5477c00a9ee7f985acc1115f17a854417c47b9`

Arquivo gerado automaticamente pelo workflow `security-report.yml` a cada push na `main`. Não edite manualmente.

## Dependências NuGet

Fonte: `dotnet list package --vulnerable --include-transitive`, com a base de advisories do NuGet.

| Severidade | Quantidade |
|---|---|
| High | 12 |
| Medium | 7 |

| Severidade | Alvo | Pacote ou tipo | Versão | Corrigida em | Escopo ou descrição | Identificador |
|---|---|---|---|---|---|---|
| High | AutoGarage.Api.csproj | Microsoft.Bcl.Cryptography | 10.0.2 | - | transitiva | [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) |
| High | AutoGarage.Api.csproj | System.Security.Cryptography.Pkcs | 9.0.0 | - | transitiva | [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx) |
| High | AutoGarage.Application.UnitTests.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | transitiva | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.Application.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | transitiva | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.CommonTestUtilities.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | transitiva | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.Communication.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | direta | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.Infrastructure.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | transitiva | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.Infrastructure.csproj | Microsoft.Bcl.Cryptography | 10.0.2 | - | transitiva | [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) |
| High | AutoGarage.Infrastructure.csproj | Microsoft.Extensions.Identity.Core | 2.3.12 | - | transitiva | [GHSA-fq9x-gv3c-8fxr](https://github.com/advisories/GHSA-fq9x-gv3c-8fxr) |
| High | AutoGarage.IntegrationTests.csproj | Microsoft.AspNetCore.Mvc.Core | 2.3.13 | - | transitiva | [GHSA-c35g-x539-955v](https://github.com/advisories/GHSA-c35g-x539-955v) |
| High | AutoGarage.IntegrationTests.csproj | Microsoft.Bcl.Cryptography | 10.0.2 | - | transitiva | [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) |
| High | AutoGarage.IntegrationTests.csproj | Microsoft.Extensions.Identity.Core | 2.3.12 | - | transitiva | [GHSA-fq9x-gv3c-8fxr](https://github.com/advisories/GHSA-fq9x-gv3c-8fxr) |
| Medium | AutoGarage.Api.csproj | System.Security.Cryptography.Pkcs | 9.0.0 | - | transitiva | [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7) |
| Medium | AutoGarage.Application.UnitTests.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |
| Medium | AutoGarage.Application.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |
| Medium | AutoGarage.CommonTestUtilities.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |
| Medium | AutoGarage.Communication.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |
| Medium | AutoGarage.Infrastructure.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |
| Medium | AutoGarage.IntegrationTests.csproj | Microsoft.AspNetCore.WebUtilities | 2.3.11 | - | transitiva | [GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6) |

## Imagem Docker

Fonte: Trivy, sobre a imagem construída a partir do `Dockerfile` (sistema operacional e bibliotecas do runtime).

| Severidade | Quantidade |
|---|---|
| High | 3 |
| Medium | 63 |
| Low | 5 |

| Severidade | Alvo | Pacote ou tipo | Versão | Corrigida em | Escopo ou descrição | Identificador |
|---|---|---|---|---|---|---|
| High | app/AutoGarage.Api.deps.json | Microsoft.Bcl.Cryptography | 10.0.2 | 10.0.16, 11.0.1 | biblioteca | [CVE-2026-128145](https://avd.aquasec.com/nvd/cve-2026-128145) |
| High | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-136270](https://avd.aquasec.com/nvd/cve-2026-136270) |
| High | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-136270](https://avd.aquasec.com/nvd/cve-2026-136270) |
| Medium | imagem (ubuntu 24.04) | bsdutils | 1:2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | dash | 0.5.12-6ubuntu5 | sem correção | sistema operacional | [CVE-2026-102473](https://avd.aquasec.com/nvd/cve-2026-102473) |
| Medium | imagem (ubuntu 24.04) | dash | 0.5.12-6ubuntu5 | sem correção | sistema operacional | [CVE-2026-102474](https://avd.aquasec.com/nvd/cve-2026-102474) |
| Medium | imagem (ubuntu 24.04) | dpkg | 1.22.6ubuntu6.6 | sem correção | sistema operacional | [CVE-2026-91094](https://avd.aquasec.com/nvd/cve-2026-91094) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | 14.2.0-4ubuntu2~24.04.2 | sistema operacional | [CVE-2026-102010](https://avd.aquasec.com/nvd/cve-2026-102010) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114690](https://avd.aquasec.com/nvd/cve-2026-114690) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114691](https://avd.aquasec.com/nvd/cve-2026-114691) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115455](https://avd.aquasec.com/nvd/cve-2026-115455) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115456](https://avd.aquasec.com/nvd/cve-2026-115456) |
| Medium | imagem (ubuntu 24.04) | gcc-14-base | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-125709](https://avd.aquasec.com/nvd/cve-2026-125709) |
| Medium | imagem (ubuntu 24.04) | libblkid1 | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-100290](https://avd.aquasec.com/nvd/cve-2026-100290) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-115819](https://avd.aquasec.com/nvd/cve-2026-115819) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | sem correção | sistema operacional | [CVE-2026-121757](https://avd.aquasec.com/nvd/cve-2026-121757) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-121758](https://avd.aquasec.com/nvd/cve-2026-121758) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-124024](https://avd.aquasec.com/nvd/cve-2026-124024) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-126765](https://avd.aquasec.com/nvd/cve-2026-126765) |
| Medium | imagem (ubuntu 24.04) | libc-bin | 2.39-0ubuntu8.12 | sem correção | sistema operacional | [CVE-2026-145112](https://avd.aquasec.com/nvd/cve-2026-145112) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-100290](https://avd.aquasec.com/nvd/cve-2026-100290) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-115819](https://avd.aquasec.com/nvd/cve-2026-115819) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | sem correção | sistema operacional | [CVE-2026-121757](https://avd.aquasec.com/nvd/cve-2026-121757) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-121758](https://avd.aquasec.com/nvd/cve-2026-121758) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-124024](https://avd.aquasec.com/nvd/cve-2026-124024) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | 2.39-0ubuntu8.13 | sistema operacional | [CVE-2026-126765](https://avd.aquasec.com/nvd/cve-2026-126765) |
| Medium | imagem (ubuntu 24.04) | libc6 | 2.39-0ubuntu8.12 | sem correção | sistema operacional | [CVE-2026-145112](https://avd.aquasec.com/nvd/cve-2026-145112) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | 14.2.0-4ubuntu2~24.04.2 | sistema operacional | [CVE-2026-102010](https://avd.aquasec.com/nvd/cve-2026-102010) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114690](https://avd.aquasec.com/nvd/cve-2026-114690) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114691](https://avd.aquasec.com/nvd/cve-2026-114691) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115455](https://avd.aquasec.com/nvd/cve-2026-115455) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115456](https://avd.aquasec.com/nvd/cve-2026-115456) |
| Medium | imagem (ubuntu 24.04) | libgcc-s1 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-125709](https://avd.aquasec.com/nvd/cve-2026-125709) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-127039](https://avd.aquasec.com/nvd/cve-2026-127039) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-127040](https://avd.aquasec.com/nvd/cve-2026-127040) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-67693](https://avd.aquasec.com/nvd/cve-2026-67693) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-88647](https://avd.aquasec.com/nvd/cve-2026-88647) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-88648](https://avd.aquasec.com/nvd/cve-2026-88648) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-95184](https://avd.aquasec.com/nvd/cve-2026-95184) |
| Medium | imagem (ubuntu 24.04) | libgnutls30t64 | 3.8.3-1.1ubuntu3.6 | sem correção | sistema operacional | [CVE-2026-95210](https://avd.aquasec.com/nvd/cve-2026-95210) |
| Medium | imagem (ubuntu 24.04) | libicu74 | 74.2-1ubuntu3.3 | sem correção | sistema operacional | [CVE-2026-137326](https://avd.aquasec.com/nvd/cve-2026-137326) |
| Medium | imagem (ubuntu 24.04) | libmount1 | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | libsmartcols1 | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | libssl3t64 | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-120666](https://avd.aquasec.com/nvd/cve-2026-120666) |
| Medium | imagem (ubuntu 24.04) | libssl3t64 | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-121481](https://avd.aquasec.com/nvd/cve-2026-121481) |
| Medium | imagem (ubuntu 24.04) | libssl3t64 | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-95690](https://avd.aquasec.com/nvd/cve-2026-95690) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | 14.2.0-4ubuntu2~24.04.2 | sistema operacional | [CVE-2026-102010](https://avd.aquasec.com/nvd/cve-2026-102010) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114690](https://avd.aquasec.com/nvd/cve-2026-114690) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-114691](https://avd.aquasec.com/nvd/cve-2026-114691) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115455](https://avd.aquasec.com/nvd/cve-2026-115455) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-115456](https://avd.aquasec.com/nvd/cve-2026-115456) |
| Medium | imagem (ubuntu 24.04) | libstdc++6 | 14.2.0-4ubuntu2~24.04.1 | sem correção | sistema operacional | [CVE-2026-125709](https://avd.aquasec.com/nvd/cve-2026-125709) |
| Medium | imagem (ubuntu 24.04) | libsystemd0 | 255.4-1ubuntu8.19 | sem correção | sistema operacional | [CVE-2026-121876](https://avd.aquasec.com/nvd/cve-2026-121876) |
| Medium | imagem (ubuntu 24.04) | libudev1 | 255.4-1ubuntu8.19 | sem correção | sistema operacional | [CVE-2026-121876](https://avd.aquasec.com/nvd/cve-2026-121876) |
| Medium | imagem (ubuntu 24.04) | libuuid1 | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | libzstd1 | 1.5.5+dfsg2-2build1.1 | 1.5.5+dfsg2-2ubuntu0.1 | sistema operacional | [CVE-2026-124851](https://avd.aquasec.com/nvd/cve-2026-124851) |
| Medium | imagem (ubuntu 24.04) | mount | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Medium | imagem (ubuntu 24.04) | openssl | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-120666](https://avd.aquasec.com/nvd/cve-2026-120666) |
| Medium | imagem (ubuntu 24.04) | openssl | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-121481](https://avd.aquasec.com/nvd/cve-2026-121481) |
| Medium | imagem (ubuntu 24.04) | openssl | 3.0.13-0ubuntu3.18 | sem correção | sistema operacional | [CVE-2026-95690](https://avd.aquasec.com/nvd/cve-2026-95690) |
| Medium | imagem (ubuntu 24.04) | perl-base | 5.38.2-3.2ubuntu0.7 | sem correção | sistema operacional | [CVE-2026-148636](https://avd.aquasec.com/nvd/cve-2026-148636) |
| Medium | imagem (ubuntu 24.04) | perl-base | 5.38.2-3.2ubuntu0.7 | sem correção | sistema operacional | [CVE-2026-40558](https://avd.aquasec.com/nvd/cve-2026-40558) |
| Medium | imagem (ubuntu 24.04) | tar | 1.35+dfsg-3ubuntu0.4 | 1.35+dfsg-3ubuntu0.5 | sistema operacional | [CVE-2026-18477](https://avd.aquasec.com/nvd/cve-2026-18477) |
| Medium | imagem (ubuntu 24.04) | tar | 1.35+dfsg-3ubuntu0.4 | 1.35+dfsg-3ubuntu0.5 | sistema operacional | [CVE-2026-18508](https://avd.aquasec.com/nvd/cve-2026-18508) |
| Medium | imagem (ubuntu 24.04) | util-linux | 2.39.3-9ubuntu6.6 | 2.39.3-9ubuntu6.7 | sistema operacional | [CVE-2026-76642](https://avd.aquasec.com/nvd/cve-2026-76642) |
| Low | imagem (ubuntu 24.04) | gpgv | 2.4.4-2ubuntu17.6 | sem correção | sistema operacional | [CVE-2026-105712](https://avd.aquasec.com/nvd/cve-2026-105712) |
| Low | imagem (ubuntu 24.04) | libsystemd0 | 255.4-1ubuntu8.19 | sem correção | sistema operacional | [CVE-2026-40228](https://avd.aquasec.com/nvd/cve-2026-40228) |
| Low | imagem (ubuntu 24.04) | libudev1 | 255.4-1ubuntu8.19 | sem correção | sistema operacional | [CVE-2026-40228](https://avd.aquasec.com/nvd/cve-2026-40228) |
| Low | imagem (ubuntu 24.04) | login | 1:4.13+dfsg1-4ubuntu3.2 | sem correção | sistema operacional | [CVE-2024-56433](https://avd.aquasec.com/nvd/cve-2024-56433) |
| Low | imagem (ubuntu 24.04) | passwd | 1:4.13+dfsg1-4ubuntu3.2 | sem correção | sistema operacional | [CVE-2024-56433](https://avd.aquasec.com/nvd/cve-2024-56433) |

## Configuração

Fonte: Trivy, sobre `Dockerfile`, manifestos Kubernetes e Terraform. Só controles reprovados.

| Severidade | Quantidade |
|---|---|
| High | 4 |
| Medium | 12 |
| Low | 13 |

| Severidade | Alvo | Pacote ou tipo | Versão | Corrigida em | Escopo ou descrição | Identificador |
|---|---|---|---|---|---|---|
| High | infra/main.tf | terraform | - | - | SSL connections to a SQL database instance should be enforced. | [GCP-0015](https://avd.aquasec.com/misconfig/gcp-0015) |
| High | infra/main.tf | terraform | - | - | Node metadata value disables metadata concealment. | [GCP-0057](https://avd.aquasec.com/misconfig/gcp-0057) |
| High | infra/main.tf | terraform | - | - | Master authorized networks should be configured on GKE clusters | [GCP-0061](https://avd.aquasec.com/misconfig/gcp-0061) |
| High | k8s/base/deployment.yaml | kubernetes | - | - | Default security context configured | [KSV-0118](https://avd.aquasec.com/misconfig/ksv-0118) |
| Medium | infra/main.tf | terraform | - | - | Temporary file logging should be enabled for all temporary files. | [GCP-0014](https://avd.aquasec.com/misconfig/gcp-0014) |
| Medium | infra/main.tf | terraform | - | - | Ensure that logging of connections is enabled. | [GCP-0016](https://avd.aquasec.com/misconfig/gcp-0016) |
| Medium | infra/main.tf | terraform | - | - | Ensure that logging of lock waits is enabled. | [GCP-0020](https://avd.aquasec.com/misconfig/gcp-0020) |
| Medium | infra/main.tf | terraform | - | - | Ensure that logging of disconnections is enabled. | [GCP-0022](https://avd.aquasec.com/misconfig/gcp-0022) |
| Medium | infra/main.tf | terraform | - | - | Enable automated backups to recover from data-loss | [GCP-0024](https://avd.aquasec.com/misconfig/gcp-0024) |
| Medium | infra/main.tf | terraform | - | - | Ensure that logging of checkpoints is enabled. | [GCP-0025](https://avd.aquasec.com/misconfig/gcp-0025) |
| Medium | infra/main.tf | terraform | - | - | Checks for service account defined for GKE nodes | [GCP-0050](https://avd.aquasec.com/misconfig/gcp-0050) |
| Medium | infra/main.tf | terraform | - | - | Network Policy should be enabled on GKE clusters | [GCP-0056](https://avd.aquasec.com/misconfig/gcp-0056) |
| Medium | infra/main.tf | terraform | - | - | Google Compute Subnetwork Logging Disabled | [GCP-0076](https://avd.aquasec.com/misconfig/gcp-0076) |
| Medium | infra/main.tf | terraform | - | - | Google Compute Subnetwork Logging Disabled | [GCP-0076](https://avd.aquasec.com/misconfig/gcp-0076) |
| Medium | k8s/base/deployment.yaml | kubernetes | - | - | Image tag ":latest" used | [KSV-0013](https://avd.aquasec.com/misconfig/ksv-0013) |
| Medium | k8s/base/deployment.yaml | kubernetes | - | - | Seccomp policies disabled | [KSV-0104](https://avd.aquasec.com/misconfig/ksv-0104) |
| Low | Dockerfile | dockerfile | - | - | No HEALTHCHECK defined | [DS-0026](https://avd.aquasec.com/misconfig/ds-0026) |
| Low | infra/main.tf | terraform | - | - | VPC flow logs should be enabled for all subnetworks | [GCP-0029](https://avd.aquasec.com/misconfig/gcp-0029) |
| Low | infra/main.tf | terraform | - | - | VPC flow logs should be enabled for all subnetworks | [GCP-0029](https://avd.aquasec.com/misconfig/gcp-0029) |
| Low | infra/main.tf | terraform | - | - | Clusters should have IP aliasing enabled | [GCP-0049](https://avd.aquasec.com/misconfig/gcp-0049) |
| Low | infra/main.tf | terraform | - | - | Clusters should be configured with Labels | [GCP-0051](https://avd.aquasec.com/misconfig/gcp-0051) |
| Low | infra/main.tf | terraform | - | - | Ensure Container-Optimized OS (cos) is used for Kubernetes Engine Clusters Node image | [GCP-0054](https://avd.aquasec.com/misconfig/gcp-0054) |
| Low | infra/main.tf | terraform | - | - | Kubernetes should have 'Automatic upgrade' enabled | [GCP-0058](https://avd.aquasec.com/misconfig/gcp-0058) |
| Low | infra/main.tf | terraform | - | - | Kubernetes should have 'Automatic repair' enabled | [GCP-0063](https://avd.aquasec.com/misconfig/gcp-0063) |
| Low | infra/main.tf | terraform | - | - | Google Compute Subnetwork with Private Google Access Disabled | [GCP-0075](https://avd.aquasec.com/misconfig/gcp-0075) |
| Low | k8s/base/deployment.yaml | kubernetes | - | - | Runs with UID <= 10000 | [KSV-0020](https://avd.aquasec.com/misconfig/ksv-0020) |
| Low | k8s/base/deployment.yaml | kubernetes | - | - | Runs with GID <= 10000 | [KSV-0021](https://avd.aquasec.com/misconfig/ksv-0021) |
| Low | k8s/base/deployment.yaml | kubernetes | - | - | Runtime/Default Seccomp profile not set | [KSV-0030](https://avd.aquasec.com/misconfig/ksv-0030) |
| Low | k8s/base/deployment.yaml | kubernetes | - | - | Workloads in the default namespace | [KSV-0110](https://avd.aquasec.com/misconfig/ksv-0110) |
