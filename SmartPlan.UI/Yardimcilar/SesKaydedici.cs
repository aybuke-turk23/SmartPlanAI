using NAudio.Wave;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Varsayılan mikrofondan bellekte WAV kaydı (16 kHz, 16 bit, mono: konuşma için yeterli ve küçük).
/// Kayıt diske yazılmaz. Olaylar arayüz iş parçacığında tetiklenir (WaveIn kendi iş parçacığında çalışır;
/// olaylar oluşturulduğu SynchronizationContext'e aktarılır).
/// </summary>
public sealed class SesKaydedici : IDisposable
{
    /// <summary>Kaydın en uzun süresi; dolunca kayıt kendiliğinden durur.</summary>
    public static readonly TimeSpan EnUzunSure = TimeSpan.FromMinutes(3);

    private static readonly WaveFormat Bicim = new(16000, 16, 1);

    private readonly SynchronizationContext? _baglam = SynchronizationContext.Current;
    private WaveIn? _mikrofon;
    private MemoryStream? _akis;
    private WaveFileWriter? _yazici;
    private long _toplamBayt;

    /// <summary>Kayıt sürerken anlık ses seviyesi (0-1) ve geçen süre; arayüzde ölçer için.</summary>
    public event EventHandler<(float Seviye, TimeSpan Sure)>? Ilerledi;

    /// <summary>
    /// Kayıt bitti (kullanıcı durdurdu ya da süre doldu). Hata olduysa <see cref="Exception"/> doludur.
    /// </summary>
    public event EventHandler<Exception?>? Durdu;

    public bool KayitYapiliyor => _mikrofon is not null;

    /// <summary>Bilgisayarda kayıt yapılabilecek bir mikrofon var mı.</summary>
    public static bool MikrofonVar => WaveIn.DeviceCount > 0;

    public TimeSpan Sure => TimeSpan.FromSeconds((double)_toplamBayt / Bicim.AverageBytesPerSecond);

    public void Baslat()
    {
        if (KayitYapiliyor)
            return;

        if (!MikrofonVar)
            throw new InvalidOperationException("Bilgisayarda bir mikrofon bulunamadı.");

        _akis = new MemoryStream();
        _yazici = new WaveFileWriter(new KapatmayanAkis(_akis), Bicim);
        _toplamBayt = 0;

        _mikrofon = new WaveIn { WaveFormat = Bicim, BufferMilliseconds = 100 };
        _mikrofon.DataAvailable += VeriGeldi;
        _mikrofon.RecordingStopped += KayitDurdu;
        _mikrofon.StartRecording();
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

        _yazici.Write(e.Buffer, 0, e.BytesRecorded);
        _toplamBayt += e.BytesRecorded;

        // Tampondaki en yüksek genlik: 16 bit örnekler.
        var enYuksek = 0;
        for (var i = 0; i + 1 < e.BytesRecorded; i += 2)
        {
            var ornek = Math.Abs((int)BitConverter.ToInt16(e.Buffer, i));
            if (ornek > enYuksek)
                enYuksek = ornek;
        }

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
