namespace Bsm352Odev2;

public partial class VkiHesaplamaPage : ContentPage
{
    // Slider <-> Entry cift yonlu guncellemede sonsuz donguyu onleyen bayrak
    private bool _isUpdating;

    // Gecerli sinirlar
    private const double BoyMin = 100, BoyMax = 220;
    private const double KiloMin = 30, KiloMax = 200;

    public VkiHesaplamaPage()
    {
        InitializeComponent();

        // Olaylar kontroller olustuktan sonra baglanir
        sldBoy.ValueChanged += Slider_ValueChanged;
        sldKilo.ValueChanged += Slider_ValueChanged;
        txtBoy.TextChanged += Entry_TextChanged;
        txtKilo.TextChanged += Entry_TextChanged;
        txtBoy.Unfocused += Entry_Unfocused;
        txtKilo.Unfocused += Entry_Unfocused;
        txtBoy.Completed += (s, e) => txtBoy.Unfocus();
        txtKilo.Completed += (s, e) => txtKilo.Unfocus();

        VkiHesapla(); // acilista ilk degeri goster
    }

    // Gonderen kontrole gore ilgili Boy veya Kilo elemanlarini dondurur
    private (Entry giris, Slider slider, Label etiket, string ad, string birim, double min, double max) Esle(object? kaynak)
    {
        bool boy = kaynak == txtBoy || kaynak == sldBoy;
        return boy
            ? (txtBoy, sldBoy, lblBoy, "Boyunuz", "cm", BoyMin, BoyMax)
            : (txtKilo, sldKilo, lblKilo, "Kilonuz", "kg", KiloMin, KiloMax);
    }

    // Slider degisince: Entry ve etiketi guncelle, VKI'yi anlik hesapla
    private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_isUpdating) return;
        var a = Esle(sender);

        _isUpdating = true;
        double deger = Math.Round(e.NewValue);
        if (deger != a.slider.Value) a.slider.Value = deger;
        a.giris.Text = Yardimci.Goster(deger);
        a.etiket.Text = $"{a.ad}: {Yardimci.Goster(deger)} {a.birim}";
        _isUpdating = false;

        VkiHesapla();
    }

    // Entry'ye yazildikca: harfleri engelle, gecerli deger varsa Slider ve VKI'ye yansit
    private void Entry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;
        var a = Esle(sender);

        // Sadece rakam ve tek ondalik ayraca izin ver
        string temiz = Yardimci.SayiFiltrele(e.NewTextValue, true);
        if (temiz != a.giris.Text)
        {
            _isUpdating = true;
            a.giris.Text = temiz;
            a.giris.CursorPosition = temiz.Length;
            _isUpdating = false;
        }

        // Yazarken sinir disi (ornegin "1" yazarken) degerleri beklet, sadece gecerliyi yansit
        if (Yardimci.TryOndalik(temiz, out double deger) && deger >= a.min && deger <= a.max)
        {
            _isUpdating = true;
            a.slider.Value = deger;
            a.etiket.Text = $"{a.ad}: {Yardimci.Goster(deger)} {a.birim}";
            _isUpdating = false;

            VkiHesapla();
        }
    }

    // Odaktan cikinca: bos/gecersiz/sinir disi degeri duzelt ve uyar
    private async void Entry_Unfocused(object? sender, FocusEventArgs e)
    {
        var a = Esle(sender);
        double deger;

        if (!Yardimci.TryOndalik(a.giris.Text, out deger))
        {
            // Bos veya gecersiz: mevcut slider degerine don
            deger = a.slider.Value;
            await DisplayAlert("Uyarı", $"Lütfen geçerli bir değer giriniz ({a.min}-{a.max} {a.birim}).", "Tamam");
        }
        else if (deger < a.min || deger > a.max)
        {
            // Sinir disi: en yakin sinira sabitle
            deger = Math.Clamp(deger, a.min, a.max);
            await DisplayAlert("Uyarı", $"Değer {a.min} ile {a.max} {a.birim} arasında olmalıdır. {Yardimci.Goster(deger)} olarak ayarlandı.", "Tamam");
        }

        _isUpdating = true;
        a.slider.Value = deger;
        a.giris.Text = Yardimci.Goster(deger);
        a.etiket.Text = $"{a.ad}: {Yardimci.Goster(deger)} {a.birim}";
        _isUpdating = false;

        VkiHesapla();
    }

    // VKI = Kilo / ((Boy/100) * (Boy/100)) ve kategori belirleme
    private void VkiHesapla()
    {
        double boy = sldBoy.Value;
        double kilo = sldKilo.Value;
        double vki = kilo / ((boy / 100.0) * (boy / 100.0));

        lblVki.Text = vki.ToString("F2", Yardimci.Inv);

        (string durum, string renk) = vki switch
        {
            < 16.0 => ("İleri Düzeyde Zayıf", "#1E40AF"),
            < 17.0 => ("Orta Düzeyde Zayıf", "#2563EB"),
            < 18.5 => ("Hafif Düzeyde Zayıf", "#0EA5E9"),
            < 25.0 => ("Normal Kilolu", "#16A34A"),
            < 30.0 => ("Hafif Şişman / Fazla Kilolu", "#F59E0B"),
            < 35.0 => ("1. Derecede Obez", "#F97316"),
            < 40.0 => ("2. Derecede Obez", "#DC2626"),
            _ => ("3. Derecede Obez / Morbid Obez", "#7F1D1D")
        };

        lblDurum.Text = durum;
        brdDurum.BackgroundColor = Color.FromArgb(renk);
    }
}
