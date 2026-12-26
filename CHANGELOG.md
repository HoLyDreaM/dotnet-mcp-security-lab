# Değişiklik Günlüğü

Tüm önemli değişiklikler bu dosyada tutulur.

## [1.0.2] — 2026-12-26

### Düzeltildi

- İlgili makale bağlantıları blogdaki güncel adreslerle değiştirildi

## [1.0.1] — 2026-03-23

### Düzeltildi

- Denetim alan adları (`approvalToken` vb.) için değer redaksiyonu
- Yapılandırma yükleme sırası: önce `appsettings.example.json`, sonra yerel `appsettings.json`
- Kiracı uyuşmazlığında istemciye `not_found` (oracle sızıntısı kapatıldı)
- Yazma/bildirim onayında `Approver` rolü zorunluluğu
- Idempotency anahtarı kiracı kapsamı (`tenantId:key`)

### Eklendi

- Onay negatif testleri: `Update_WithoutApproval_Deny`, `Notify_WithoutApproval_Deny`

## [1.0.0] — 2026-03-23

### Eklendi

- .NET 8 stdio MCP güvenlik laboratuvarı (`mcp-security-lab`)
- Sentetik Document Workspace (kiracı izolasyonu, bellek içi seed)
- Güvenlik boru hattı: CallerContext, rol yetkilendirme, onay, idempotency, prompt enjeksiyon tarama, denetim günlüğü (redaksiyon)
- Araçlar: `search_documents`, `get_document_summary`, `update_document_status`, `request_external_notify` (stub)
- xUnit testleri (yetkisiz erişim, kiracı, idempotency, enjeksiyon, mutlu yollar)
