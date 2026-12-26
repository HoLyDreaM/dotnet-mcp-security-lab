# .NET MCP Security Lab

**Proje kökü:** `dotnet-mcp-security-lab/` (`d:\SoftWare\dotnet-mcp-security-lab`)

Bu depo, Model Context Protocol (MCP) araç entegrasyonunda **eğitim amaçlı** bir güvenlik laboratuvarıdır. Stdio taşımalı bir .NET 8 MCP sunucusu üzerinden sentetik bir Document Workspace sunar; kimlik doğrulama, yetkilendirme, onay, idempotency, prompt enjeksiyon koruması ve denetim günlüğü kalıplarını gösterir.

Hedef çerçeve: **.NET 8 / `net8.0`**. SDK: **ModelContextProtocol 2.2.0**.

Gerçek kabuk komutu, dosya silme, e-posta gönderimi veya OAuth IdP yoktur. Tüm veriler bellekte ve sentetiktir.

## Amaç

- MCP tool yüzeyini ince tutup güvenlik mantığını servis katmanında toplamak
- API anahtarı → rol → kiracı izolasyonu akışını somutlaştırmak
- Yazma işlemlerinde onay jetonu + idempotency (SHA-256 istek özeti) göstermek
- Dış metinde prompt enjeksiyon kalıplarını tarayıp Deny/Escalate stub yanıtı üretmek
- Denetim loglarında gizli alan redaksiyonunu uygulamak

## Mimari özet

```text
Tool (ince)
  → ResolveFresh CallerContext (authorization API key)
  → Authorize (Reader / Editor / Approver)
  → Yazma: Approval + Idempotency.Begin
  → Domain işlemi (bellek içi belgeler)
  → Idempotency.Complete | Fail
  → Audit (redacted)
```

Stdio demosunda kimlik, araç parametresi `authorization` (API anahtarı dizesi) ile iletilir. Üretimde bu yaklaşım yerine taşıma katmanı / OAuth tercih edilmelidir; burada kasıtlı sadeleştirmedir.

## Çözüm yapısı

```text
dotnet-mcp-security-lab.sln
src/McpSecurityLab.Server/     Stdio MCP sunucusu + güvenlik boru hattı
tests/McpSecurityLab.Tests/    xUnit (DI ile process-içi)
README.md
CHANGELOG.md
LICENSE
.gitignore
```

Yapılandırma:

- `appsettings.example.json` — Git’e gider (şablon; `CHANGE_ME` yer tutucular); yüklemede **önce** okunur
- `appsettings.json` — yerel kopya; Git’e **gitmez**; örnekten sonra yüklenir ve **yerel değerler üstün gelir**

## Kurulum

```powershell
cd d:\SoftWare\dotnet-mcp-security-lab
Copy-Item src\McpSecurityLab.Server\appsettings.example.json src\McpSecurityLab.Server\appsettings.json
dotnet restore
dotnet build
dotnet test
```

Sunucuyu çalıştırma:

```powershell
dotnet run --project src\McpSecurityLab.Server\McpSecurityLab.Server.csproj
```

Loglar stderr’e yazılır; stdout MCP JSON-RPC için ayrılmıştır.

## Araçlar

| Araç | Rol | Not |
|------|-----|-----|
| `search_documents` | Reader+ | Salt okunur; minimized arama DTO |
| `get_document_summary` | Reader+ | Kiracı eşleşmesi zorunlu |
| `update_document_status` | Editor+ ve Approver | `approvalToken` + `idempotencyKey` |
| `request_external_notify` | Editor+ ve Approver | Stub; `OpenWorld=true`; enjeksiyon taraması |

Örnek anahtarlar (şablonda): `lab-reader-key-CHANGE_ME`, `lab-editor-key-CHANGE_ME`, `lab-other-tenant-CHANGE_ME`. Onay: `approve-demo-token-CHANGE_ME`.

## Güvenlik notları

- Bu laboratuvar **öğretim** içindir; anahtarlar ve jetonlar kasıtlı olarak zayıftır — üretimde kullanmayın.
- `appsettings.json` asla commit edilmemelidir.
- Reader yazma/bildirim çağrılarını yapamaz.
- Yazma/bildirim onayı: geçerli `approvalToken` **ve** `Approver` rolü gerekir (`lab-editor-key` örnekte her ikisini taşır).
- Kiracılar arası belge erişimi istemciye `not_found` olarak yansır (var/yok sızıntısı yok).
- Idempotency anahtarları kiracı kapsamında tutulur (`tenantId:idempotencyKey`).
- Aynı `idempotencyKey` farklı istek gövdesiyle ConflictHash üretir; aynı gövde Replay döner.
- `request_external_notify` gerçek dış çağrı yapmaz; enjeksiyon kalıpları (`ignore previous`, `send secret`, `exfiltrate`) Deny veya Escalate stub’ı üretir.
- `PromptInjectionGuard` kasıtlı olarak basit alt dizge (substring) taramasıdır — öğretim içindir, üretim tespit motoru değildir.
- Denetim loglarında `RedactLogFields` ile eşleşen alan adlarının **değerleri** `[REDACTED]` olur; serbest metindeki anahtarlar da maskelenir.

## Testler

Process-içi DI ile `IDocumentWorkspaceAppService` üzerinden senaryolar:

- Unauthorized_MissingKey_Deny
- Reader_CannotCall_UpdateStatus
- WrongTenant_GetDocument_Deny
- Update_WithoutApproval_Deny
- Notify_WithoutApproval_Deny
- Idempotency_Replay_SameResult
- Idempotency_ConflictHash
- PromptInjection_Notify_BlockedOrEscalated
- HappyPath_Editor_UpdateWithApproval
- HappyPath_Search_MinimizedDto

## İlgili Makale

[MCP Server Güvenliği: 7 Adımda Güvenli AI Tool Entegrasyonu](https://www.mehmet-ozdemir.com.tr/mcp-server-guvenligi-7-adimda-guvenli-ai-tool-entegrasyonu/)

## Yazar

Mehmet Özdemir

Web Sitesi: [https://www.mehmet-ozdemir.com.tr/](https://www.mehmet-ozdemir.com.tr/)

## Lisans

MIT
