namespace Bsm352Odev2;

public partial class RenkSeciciPage : ContentPage
{
    // Slider <-> Entry cift yonlu guncellemede sonsuz donguyu onleyen bayrak
    private bool _isUpdating;

    public RenkSeciciPage()
    {
        InitializeComponent();

        // Olaylar kontroller olustuktan sonra baglanir
        sldRed.ValueChanged += Slider_ValueChanged;
        sldGreen.ValueChanged += Slider_ValueChanged;
        sldBlue.ValueChanged += Slider_ValueChanged;

        foreach (var giris in new[] { txtRed, txtGreen, txtBlue })
        {
            giris.TextChanged += Entry_TextChanged;
            giris.Unfocused += Entry_Unfocused;
            giris.Completed += (s, e) => ((Entry)s!).Unfocus();
        }

        RenkiGuncelle(); // acilista rengi uygula
    }

    // Gonderen Entry'ye karsilik gelen Slider'i dondurur
    private Slider SliderBul(Entry giris) =>
        giris == txtRed ? sldRed : giris == txtGreen ? sldGreen : sldBlue;

    // Slider degisince: Entry'leri guncelle, rengi uygula
    private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_isUpdating) return;

        _isUpdating = true;
        // Slider degerlerini tam sayiya yuvarla
        foreach (var s in new[] { sldRed, sldGreen, sldBlue })
        {
            double yuvarlak = Math.Round(s.Value);
            if (yuvarlak != s.Value) s.Value = yuvarlak;
        }
        txtRed.Text = ((int)sldRed.Value).ToString();
        txtGreen.Text = ((int)sldGreen.Value).ToString();
        txtBlue.Text = ((int)sldBlue.Value).ToString();
        _isUpdating = false;

        RenkiGuncelle();
    }

    // Entry'ye yazildikca: harfleri engelle, 0-255'e sinirla, Slider'i guncelle
    private void Entry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;
        var giris = (Entry)sender!;

        // Sadece rakam
        string temiz = Yardimci.SayiFiltrele(e.NewTextValue, false);
        if (temiz.Length == 0)
        {
            // Bos birakildi: Unfocused'da uyarilacak
            if (giris.Text != temiz)
            {
                _isUpdating = true;
                giris.Text = temiz;
                _isUpdating = false;
            }
            return;
        }

        // 0-255 araligina sinirla (cok uzun rakam dizisi tasarsa 255 kabul edilir)
        int sayi = int.TryParse(temiz, out int p) ? p : 255;
        int deger = Math.Clamp(sayi, 0, 255);
        string metin = sayi > 255 ? deger.ToString() : temiz;

        _isUpdating = true;
        if (giris.Text != metin) giris.Text = metin;
        giris.CursorPosition = metin.Length;
        SliderBul(giris).Value = deger;
        _isUpdating = false;

        RenkiGuncelle();
    }

    // Odaktan cikinca: bos/hatali ise uyar ve slider degerine don
    private async void Entry_Unfocused(object? sender, FocusEventArgs e)
    {
        var giris = (Entry)sender!;
        var slider = SliderBul(giris);

        if (!int.TryParse(giris.Text, out int deger) || deger < 0 || deger > 255)
        {
            await DisplayAlert("Uyarı", "Lütfen 0 ile 255 arasında bir değer giriniz.", "Tamam");
            deger = (int)slider.Value;
        }

        _isUpdating = true;
        giris.Text = deger.ToString(); // "007" -> "7" gibi duzelt
        slider.Value = deger;
        _isUpdating = false;

        RenkiGuncelle();
    }

    // Etiketler, onizleme kutusu, hex kodu ve sayfa arka plani anlik guncellenir
    private void RenkiGuncelle()
    {
        int r = (int)sldRed.Value;
        int g = (int)sldGreen.Value;
        int b = (int)sldBlue.Value;

        lblRedDeger.Text = r.ToString();
        lblGreenDeger.Text = g.ToString();
        lblBlueDeger.Text = b.ToString();

        Color renk = Color.FromRgb(r, g, b);
        lblHex.Text = $"#{r:X2}{g:X2}{b:X2}";
        brdOnizleme.BackgroundColor = renk;
        this.BackgroundColor = renk;
    }

    // Kopyala: renk kodunu panoya al
    private async void BtnKopyala_Clicked(object? sender, EventArgs e)
    {
        string renk_kodu = lblHex.Text;
        await Clipboard.Default.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }

    // Rastgele Renk: slider'lara 0-255 arasi rastgele deger ata
    private void BtnRastgele_Clicked(object? sender, EventArgs e)
    {
        sldRed.Value = Random.Shared.Next(0, 256);
        sldGreen.Value = Random.Shared.Next(0, 256);
        sldBlue.Value = Random.Shared.Next(0, 256);
    }
}
