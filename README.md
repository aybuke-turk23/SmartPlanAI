# SmartPlan AI

SmartPlan AI, kullanıcıların günlük görev, alışkanlık ve zaman planlarını yönetmelerini sağlayan yapay zeka destekli bir masaüstü uygulamasıdır. Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmektedir.

## Özellikler

- **Görev yönetimi:** Görev ekleme, listeleme, güncelleme ve silme (CRUD); kategori, öncelik ve durum bilgisi
- **Alışkanlık takibi:** Günlük ve haftalık alışkanlıkların işaretlenmesi ve seri (streak) hesabı
- **Zaman planı:** Takvimde gün, hafta ve ay görünümüyle planlama
- **Yapay zeka ile "Günümü Planla":** Açık görevlere göre günlük plan önerisi; kullanıcı onayladıklarını takvime ekler
- **Sesle planlama (teslim sürümünde kapalı):** Kullanıcının gününü mikrofona anlatıp kaydın yapay zekayla plana çevrilmesi için geliştirildi. Bazı mikrofon ve sürücülerde kayıt başlatılamadığı için düğmesi gizlendi; kod projede duruyor
- **Doğal dille görev ekleme:** "Cuma 17:00'ye kadar fizik raporunu bitir, önemli" gibi serbest metinden görev oluşturma
- **Haftalık özet:** Haftanın tamamlanan, açık ve kaçırılan görevleri, takvimdeki toplam süre ve alışkanlık başarısı
- **Dışa aktarma:** Görev ve alışkanlık listeleri ile haftalık özetin Excel (.xlsx) ve PDF olarak kaydedilmesi
- **Modern arayüz:** Windows 11 tarzı WXI teması, SVG ikonlar, öncelik ve durum ikonları, takvimde önceliğe göre renkler, açık görev ve alışkanlık özetini gösteren durum çubuğu

## Rapor ve Kurulum Dosyası

- **Proje raporu:** [Rapor/SmartPlanAI_Final_Raporu.pdf](Rapor/SmartPlanAI_Final_Raporu.pdf) ([Word sürümü](Rapor/SmartPlanAI_Final_Raporu.docx))
- **Kurulum dosyası (setup .exe):** [SmartPlanAI_Kurulum.exe](https://github.com/aybuke-turk23/SmartPlanAI/releases/download/v1.0.0/SmartPlanAI_Kurulum.exe), [v1.0.0 sürüm sayfası](https://github.com/aybuke-turk23/SmartPlanAI/releases/tag/v1.0.0). Kurulum için yalnızca SQL Server Express LocalDB gerekir; .NET uygulamayla birlikte gelir. Adımlar raporun "Proje Teslim" bölümündedir.

## Teknolojiler

- C#
- .NET 9
- Windows Forms
- DevExpress WinForms
- SQL Server LocalDB + Entity Framework Core
- Google Gemini API (HttpClient ile; konuşmayı yazıya dökme de Gemini ile yapılır)
- NAudio (mikrofondan ses kaydı)

## Mimari

Çözüm dört katmandan oluşur:

| Proje | Sorumluluk |
| --- | --- |
| `SmartPlan.Entities` | Varlık (entity) sınıfları |
| `SmartPlan.DataAccess` | Veritabanı erişimi |
| `SmartPlan.Business` | İş kuralları ve servisler |
| `SmartPlan.UI` | Windows Forms arayüzü |
| `SmartPlan.Tests` | İş katmanı için birim testleri (xUnit) |

Bağımlılık yönü tek yönlüdür:

```
UI → Business → DataAccess → Entities
```

`SmartPlan.Entities` projesine diğer katmanlar doğrudan da referans verir.

## Kurulum

### Gereksinimler

- Windows 10 ya da 11
- Visual Studio 2022 (17.12 veya üzeri), **.NET masaüstü geliştirme** iş yüküyle
- .NET 9 SDK (Visual Studio ile birlikte gelir)
- SQL Server Express LocalDB: Visual Studio Installer'da **Veri depolama ve işleme** iş yükü ya da tek bileşen olarak *SQL Server Express LocalDB* seçilerek kurulur
- DevExpress WinForms 26.1 (lisans ya da 30 günlük deneme sürümü)
- Yapay zeka özellikleri için (isteğe bağlı) bir Google Gemini API anahtarı

### Adımlar

1. Repoyu klonlayın:

   ```
   git clone https://github.com/aybuke-turk23/SmartPlanAI.git
   ```

2. DevExpress paketlerinin indirilebilmesi için NuGet kaynağını tanımlayın:
   - DevExpress kurulum programı (Unified Component Installer) ile kurulum yaptıysanız yerel paket kaynağı kendiliğinden eklenir; bu adımı atlayabilirsiniz.
   - Kurmadıysanız [nuget.devexpress.com](https://nuget.devexpress.com) adresinden kişisel kaynak adresinizi alın ve ekleyin:

     ```
     dotnet nuget add source https://nuget.devexpress.com/<KAYNAK_ANAHTARINIZ>/api/v3/index.json -n DevExpress
     ```

3. `SmartPlan.sln` dosyasını Visual Studio'da açın, `SmartPlan.UI` projesini başlangıç projesi yapın ve **F5** ile çalıştırın. Komut satırından çalıştırmak için:

   ```
   dotnet run --project SmartPlan.UI
   ```

4. Veritabanı için ek bir işlem gerekmez: uygulama ilk açılışta LocalDB üzerinde `SmartPlanDb` veritabanını oluşturur ve bekleyen migration'ları uygular. Bağlantı cümlesi `SmartPlan.DataAccess/VeritabaniAyarlari.cs` dosyasındadır.

### Yapay zeka (Gemini) ayarı

"Günümü Planla" ve "Doğal Dille Ekle" özellikleri Google Gemini API'sini kullanır. Bu özellikler dışında uygulama anahtar olmadan da çalışır.

1. [Google AI Studio](https://aistudio.google.com/apikey) üzerinden bir API anahtarı oluşturun.
2. Anahtarı kullanıcı ortam değişkeni olarak tanımlayın (komut istemi ya da PowerShell):

   ```
   setx GEMINI_API_KEY "api-anahtariniz"
   ```

3. Uygulamayı (Visual Studio'dan çalıştırıyorsanız Visual Studio'yu) kapatıp yeniden açın; yeni ortam değişkeni ancak böyle görülür.

Anahtar yalnızca ortam değişkeninde tutulur, repoya eklenmez. Kullanılan model varsayılan olarak `gemini-3.5-flash-lite`'tır; başka bir model için `GEMINI_MODEL` ortam değişkenine model adı verilebilir.

### Sorun giderme

- **"Veritabanına bağlanılamadı" hatası:** LocalDB'nin kurulu ve çalışır olduğunu kontrol edin: `sqllocaldb info` komutu `MSSQLLocalDB` örneğini listelemelidir. Gerekirse `sqllocaldb start MSSQLLocalDB` ile başlatın.
- **DevExpress paketleri bulunamıyor:** 2. adımdaki NuGet kaynağının eklendiğini `dotnet nuget list source` ile kontrol edin.
- **Dışa aktarılan dosya kaydedilemiyor:** Aynı adlı dosya Excel'de ya da bir PDF okuyucuda açıksa kapatıp tekrar deneyin.

## Testler

`SmartPlan.Tests` projesi iş katmanını (servisler, seri hesabı, yapay zeka yanıtlarının ayrıştırılması) xUnit ile test eder. Testler veritabanı, DevExpress ya da Gemini API anahtarı gerektirmez: veri erişimi bellekte çalışan sahte bir repository ile, yapay zeka çağrıları sahte bir istemciyle yapılır.

Visual Studio'da **Test > Tüm Testleri Çalıştır** ile ya da komut satırından:

```
dotnet test SmartPlan.Tests
```

## Kullanım

| Sayfa | Yapılabilenler |
| --- | --- |
| Görevler | Görev ekleme, düzenleme, silme ve tamamlama; doğal dille görev ekleme; listeyi Excel'e ya da PDF'e aktarma |
| Alışkanlıklar | Alışkanlık ekleme; "Bugün Yapıldı" işareti (listedeki kutuya tıklayarak da olur); seri takibi; Excel/PDF'e aktarma |
| Plan | Takvimde plan öğesi ekleme, sürükleyip taşıma, boyutlandırma; "Günümü Planla" ile yapay zekadan gün planı alma. Öğeler bağlı görevin önceliğine göre renklenir: acil kırmızı, yüksek turuncu, orta mavi, düşük yeşil; görevsiz ve kapanmış görevlere bağlı öğeler gri |
| Rapor | Haftalık özet; haftalar arasında gezinme; özeti Excel'e ya da PDF'e aktarma |

## Proje Durumu

Sesle planlama dışındaki bütün özellikler tamamlanmıştır. Sesle planlama teslim sürümünde kapalıdır (bkz. raporun 4. bölümü).
