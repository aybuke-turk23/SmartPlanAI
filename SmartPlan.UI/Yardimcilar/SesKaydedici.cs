using NAudio.Wave;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Varsayılan mikrofondan bellekte WAV kaydı (16 kHz, 16 bit, mono: konuşma için yeterli ve küçük).
/// Mikrofon 16 kHz'i açmayı reddederse 44.1 / 48 kHz'de açılır ve ses 16 kHz'e indirgenerek kaydedilir.
/// Kayıt diske yazılmaz. Olaylar arayüz iş parçacığında tetiklenir (WaveIn kendi iş parçacığında çalışır;
/// olaylar oluşturulduğu SynchronizationContext'e aktarılır).
/// </summary>
public sealed class SesKaydedici : IDisposable
{
    /// <summary>Kaydın en uzun süresi; dolunca kayıt kendiliğinden durur.</summary>
    public static readonly TimeSpan EnUzunSure = TimeSpan.FromMinutes(3);

    /// <summary>Kaydın hedef hızı; WAV dosyası bu hızda yazılır.</summary>
    private const int HedefHiz = 16000;

    /// <summary>Denenecek mikrofon hızları, sırayla. Önce hedef hız denenir.</summary>
    private static readonly int[] DenenecekHizlar = [HedefHiz, 44100, 48000];

    private static readonly WaveFormat HedefBicim = new(HedefHiz, 16, 1);

    private readonly SynchronizationContext? _baglam = SynchronizationContext.Current;
    private WaveIn? _mikrofon;
    private MemoryStream? _akis;
    private WaveFileWriter? _yazici;
    private long _toplamBayt;

    // Yeniden örnekleme durumu: mikrofonun gerçek hızı ve şimdiye kadar işlenen örnekler.
    private int _girisHizi;
    private long _girisOrnekSayisi;
    private long _cikisOrnekSayisi;

    /// <summary>Kayıt sürerken anlık ses seviyesi (0-1) ve geçen süre; arayüzde ölçer için.</summary>
    public event EventHandler<(float Seviye, TimeSpan Sure)>? Ilerledi;

    /// <summary>
    /// Kayıt bitti (kullanıcı durdurdu ya da süre doldu). Hata olduysa <see cref="Exception"/> doludur.
    /// </summary>
    public event EventHandler<Exception?>? Durdu;

    public bool KayitYapiliyor => _mikrofon is not null;

    /// <summary>Bilgisayarda kayıt yapılabilecek bir mikrofon var mı.</summary>
    public static bool MikrofonVar => WaveIn.DeviceCount > 0;

    public TimeSpan Sure => TimeSpan.FromSeconds((double)_toplamBayt / HedefBicim.AverageBytesPerSecond);

    public void Baslat()
    {
        if (KayitYapiliyor)
            return;

        if (!MikrofonVar)
            throw new InvalidOperationException("Bilgisayarda bir mikrofon bulunamadı.");

        Exception? sonHata = null;
        foreach (var hiz in DenenecekHizlar)
        {
            if (DeneBaslat(hiz, out sonHata))
                return;
        }

        throw new InvalidOperationException(
            $"Mikrofon kayda açılamadı. Son hata: {sonHata?.Message}", sonHata);
    }

    private bool DeneBaslat(int girisHizi, out Exception? hata)
    {
        hata = null;

        _akis = new MemoryStream();
        _yazici = new WaveFileWriter(new KapatmayanAkis(_akis), HedefBicim);
        _toplamBayt = 0;
        _girisHizi = girisHizi;
        _girisOrnekSayisi = 0;
        _cikisOrnekSayisi = 0;

        var mikrofon = new WaveIn { WaveFormat = new WaveFormat(girisHizi, 16, 1), BufferMilliseconds = 100 };
        mikrofon.DataAvailable += VeriGeldi;
        mikrofon.RecordingStopped += KayitDurdu;
        _mikrofon = mikrofon;

        try
        {
            mikrofon.StartRecording();
            return true;
        }
        catch (Exception ex)
        {
            hata = ex;
            _mikrofon = null;
            mikrofon.DataAvailable -= VeriGeldi;
            mikrofon.RecordingStopped -= KayitDurdu;
            mikrofon.Dispose();

            _yazici?.Dispose();
            _yazici = null;
            _akis?.Dispose();
            _akis = null;
            return false;
        }
    }

    public void Durdur() => _mikrofon?.StopRecording();

    /// <summary>
    /// Son kaydın WAV dosyası olarak baytları; kayıt yoksa boş dizi.
    /// </summary>
    public byte[] Kayit { get; private set; } = [];

    private void VeriGeldi(object? sender, WaveInEventArgs e)
    {
        if (_yazici is null)
            return;

        // Mikrofon mono 16 bit verir; her örneği hedef hıza (16 kHz) en yakın komşu yöntemiyle indirger.
        var girisSayisi = e.BytesRecorded / 2;
        var cikis = new short[girisSayisi * HedefHiz / _girisHizi + 2];
        var cikisSayisi = 0;
        var enYuksek = 0;

        for (var i = 0; i < girisSayisi; i++)
        {
            var ornek = BitConverter.ToInt16(e.Buffer, i * 2);
            enYuksek = Math.Max(enYuksek, Math.Abs((int)ornek));

            // Bu giriş örneğinin zaman aralığına düşen tüm hedef örnekleri yaz.
            while (_cikisOrnekSayisi * _girisHizi < (_girisOrnekSayisi + 1) * HedefHiz)
            {
                cikis[cikisSayisi++] = ornek;
                _cikisOrnekSayisi++;
            }

            _girisOrnekSayisi++;
        }

        var bayt = new byte[cikisSayisi * 2];
        Buffer.BlockCopy(cikis, 0, bayt, 0, bayt.Length);
        _yazici.Write(bayt, 0, bayt.Length);
        _toplamBayt += bayt.Length;

        var sure = Sure;
        Bildir(() => Ilerledi?.Invoke(this, (Math.Min(1f, enYuksek / 32768f), sure)));

        if (sure >= EnUzunSure)
            _mikrofon?.StopRecording();
    }

    private void KayitDurdu(object? sender, StoppedEventArgs e)
    {
        _yazici?.Flush();
        _yazici?.Dispose();
        _yazici = null;

        Kayit = _akis?.ToArray() ?? [];
        _akis?.Dispose();
        _akis = null;

        if (_mikrofon is not null)
        {
            _mikrofon.DataAvailable -= VeriGeldi;
            _mikrofon.RecordingStopped -= KayitDurdu;
            _mikrofon.Dispose();
            _mikrofon = null;
        }

        Bildir(() => Durdu?.Invoke(this, e.Exception));
    }

    private void Bildir(Action islem)
    {
        if (_baglam is null)
            islem();
        else
            _baglam.Post(_ => islem(), null);
    }

    public void Dispose()
    {
        if (_mikrofon is not null)
        {
            _mikrofon.DataAvailable -= VeriGeldi;
            _mikrofon.RecordingStopped -= KayitDurdu;
            _mikrofon.StopRecording();
            _mikrofon.Dispose();
            _mikrofon = null;
        }

        _yazici?.Dispose();
        _akis?.Dispose();
    }

    /// <summary>
    /// WaveFileWriter kapatılırken alttaki MemoryStream açık kalsın diye araya giren akış.
    /// </summary>
    private sealed class KapatmayanAkis(Stream ic) : Stream
    {
        public override bool CanRead => ic.CanRead;
        public override bool CanSeek => ic.CanSeek;
        public override bool CanWrite => ic.CanWrite;
        public override long Length => ic.Length;

        public override long Position
        {
            get => ic.Position;
            set => ic.Position = value;
        }

        public override void Flush() => ic.Flush();
        public override int Read(byte[] buffer, int offset, int count) => ic.Read(buffer, offset, count);
        public override long Seek(long offset, SeekOrigin origin) => ic.Seek(offset, origin);
        public override void SetLength(long value) => ic.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => ic.Write(buffer, offset, count);

        protected override void Dispose(bool disposing)
        {
            // Bilerek boş: alttaki akış kapatılmaz.
        }
    }
}
