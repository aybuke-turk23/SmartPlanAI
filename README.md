# SmartPlan AI

SmartPlan AI, kullanıcıların günlük görev, alışkanlık ve zaman planlarını yönetmelerini sağlayan yapay zeka destekli bir masaüstü uygulamasıdır. Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmektedir.

## Planlanan Özellikler

- **Görev yönetimi:** Görev ekleme, listeleme, güncelleme ve silme (CRUD); kategori, öncelik ve durum bilgisi
- **Alışkanlık takibi:** Günlük alışkanlıkların işaretlenmesi ve seri (streak) hesabı
- **Zaman planı:** Takvim görünümünde planlama
- **Yapay zeka ile "Günümü Planla":** Görevlere göre günlük plan önerisi
- **Doğal dille görev ekleme:** Serbest metinden görev oluşturma
- **Haftalık özet:** Haftanın görev ve alışkanlık özeti
- **Dışa aktarma:** Excel ve PDF formatında dışa aktarma

## Teknolojiler

- C#
- .NET 9
- Windows Forms
- DevExpress WinForms
- SQL Server LocalDB + Entity Framework Core
- Google Gemini API (HttpClient ile)

## Mimari

Çözüm dört katmandan oluşur:

| Proje | Sorumluluk |
| --- | --- |
| `SmartPlan.Entities` | Varlık (entity) sınıfları |
| `SmartPlan.DataAccess` | Veritabanı erişimi |
| `SmartPlan.Business` | İş kuralları ve servisler |
| `SmartPlan.UI` | Windows Forms arayüzü |

Bağımlılık yönü tek yönlüdür:

```
UI → Business → DataAccess → Entities
```

`SmartPlan.Entities` projesine diğer katmanlar doğrudan da referans verir.

## Kurulum

Yakında eklenecek.

Gemini API anahtarı `GEMINI_API_KEY` ortam değişkeninde tutulur; anahtar repoya eklenmez. Kullanılan model varsayılan olarak `gemini-3.5-flash-lite`'tır; başka bir model için `GEMINI_MODEL` ortam değişkenine model adı verilebilir. Ortam değişkenini tanımladıktan sonra uygulamayı (Visual Studio'dan çalıştırılıyorsa Visual Studio'yu) yeniden başlatmak gerekir.

## Proje Durumu

Proje geliştirme aşamasındadır.
