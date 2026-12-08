using System.Globalization;
using System.Text;

namespace Bsm352Odev2;

/// <summary>
/// Tum sayfalarda ortak kullanilan giris filtreleme ve bicimlendirme yardimcilari.
/// </summary>
public static class Yardimci
{
    public static readonly CultureInfo Tr = new("tr-TR");
    public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // Metindeki harf ve gecersiz karakterleri temizler.
    // ondalikIzinli = true ise ilk '.' veya ',' karakteri '.' olarak korunur.
    public static string SayiFiltrele(string? metin, bool ondalikIzinli)
    {
        if (string.IsNullOrEmpty(metin)) return "";
        var sb = new StringBuilder();
        bool ayracVar = false;
        foreach (char c in metin)
        {
            if (char.IsAsciiDigit(c))
                sb.Append(c);
            else if (ondalikIzinli && (c == '.' || c == ',') && !ayracVar)
            {
                sb.Append('.');
                ayracVar = true;
            }
        }
        return sb.ToString();
    }

    // Sadece rakam iceren metni binlik ayracli (50.000) hale getirir.
    public static string BinlikFormatla(string rakamlar)
    {
        rakamlar = rakamlar.TrimStart('0');
        if (rakamlar.Length == 0) return "";
        if (rakamlar.Length > 12) rakamlar = rakamlar[..12]; // tasmayi onle
        return long.Parse(rakamlar, Inv).ToString("N0", Tr);
    }

    // '.' ayracli metni double'a cevirir (kultur bagimsiz).
    public static bool TryOndalik(string? metin, out double deger)
    {
        deger = 0;
        if (string.IsNullOrWhiteSpace(metin)) return false;
        return double.TryParse(metin.Replace(',', '.'), NumberStyles.Float, Inv, out deger);
    }

    // Degeri en fazla 1 ondalikla yazar (165 veya 169.4)
    public static string Goster(double deger) => deger.ToString("0.#", Inv);
}
