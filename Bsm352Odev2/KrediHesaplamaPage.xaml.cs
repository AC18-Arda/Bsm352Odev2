namespace Bsm352Odev2;

public partial class KrediHesaplamaPage : ContentPage
{
    // Slider/Entry cift yonlu guncellemelerde sonsuz donguyu onleyen bayrak
    private bool _isUpdating;

    public KrediHesaplamaPage()
    {
        InitializeComponent();

        // Olaylar, kontroller olustuktan sonra baglanir (acilista null hatasi olmasin)
        txtTutar.TextChanged += TxtTutar_TextChanged;
        txtFaiz.TextChanged += TxtFaiz_TextChanged;
        sldVade.ValueChanged += SldVade_ValueChanged;
    }

    // Kredi tutari: harfleri engelle, her 3 basamakta binlik ayraci (.) koy
    private void TxtTutar_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;

        string rakamlar = Yardimci.SayiFiltrele(e.NewTextValue, false);
        string bicimli = Yardimci.BinlikFormatla(rakamlar);

        if (bicimli != txtTutar.Text)
        {
            _isUpdating = true;
            txtTutar.Text = bicimli;
            txtTutar.CursorPosition = bicimli.Length; // imleci sona al
            _isUpdating = false;
        }
    }

    // Faiz orani: sadece rakam ve tek ondalik ayraci
    private void TxtFaiz_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;

        string temiz = Yardimci.SayiFiltrele(e.NewTextValue, true);
        if (temiz != txtFaiz.Text)
        {
            _isUpdating = true;
            txtFaiz.Text = temiz;
            txtFaiz.CursorPosition = temiz.Length;
            _isUpdating = false;
        }
    }

    // Vade slider'i: tam sayiya yuvarla ve etiketi guncelle
    private void SldVade_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_isUpdating) return;

        _isUpdating = true;
        double vade = Math.Round(e.NewValue);
        if (vade != sldVade.Value) sldVade.Value = vade;
        lblVade.Text = $"{(int)vade} Ay";
        _isUpdating = false;
    }

    // Hesapla butonu: validasyon + kredi hesabi
    private async void BtnHesapla_Clicked(object? sender, EventArgs e)
    {
        // 1) Kredi turu secili mi?
        if (pckKrediTuru.SelectedIndex < 0)
        {
            await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // 2) Tutar: binlik noktalari temizleyip sayiya cevir
        string tutarMetni = (txtTutar.Text ?? "").Replace(".", "");
        if (!long.TryParse(tutarMetni, out long tutar) || tutar <= 0)
        {
            await DisplayAlert("Uyarı", "Lütfen geçerli bir kredi tutarı giriniz (0'dan büyük).", "Tamam");
            return;
        }

        // 3) Faiz orani: bos, gecersiz veya sinir disi kontrolu
        if (!Yardimci.TryOndalik(txtFaiz.Text, out double oran) || oran <= 0 || oran > 100)
        {
            await DisplayAlert("Uyarı", "Faiz oranı 0'dan büyük ve en fazla 100 olmalıdır.", "Tamam");
            return;
        }

        int vade = (int)Math.Round(sldVade.Value);
        if (vade < 1)
        {
            await DisplayAlert("Uyarı", "Vade en az 1 ay olmalıdır.", "Tamam");
            return;
        }

        // Kredi turune gore vergi oranlari (KKDF, BSMV)
        (double kkdf, double bsmv) = pckKrediTuru.SelectedIndex switch
        {
            0 => (0.15, 0.10), // Ihtiyac
            1 => (0.0, 0.0),   // Konut
            2 => (0.15, 0.05), // Tasit
            _ => (0.0, 0.05)   // Ticari
        };

        // Odevde verilen kesin formuller
        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
        double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        if (double.IsNaN(taksit) || double.IsInfinity(taksit))
        {
            await DisplayAlert("Uyarı", "Girilen değerlerle hesaplama yapılamadı.", "Tamam");
            return;
        }

        lblTaksit.Text = taksit.ToString("N2", Yardimci.Tr) + " TL";
        lblToplamOdeme.Text = toplamOdeme.ToString("N2", Yardimci.Tr) + " TL";
        lblToplamFaiz.Text = toplamFaiz.ToString("N2", Yardimci.Tr) + " TL";
    }
}
