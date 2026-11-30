using System.Globalization;
using System.Text;

namespace hastaKayit2026.Data;

public static class CsvYardimcisi
{
    public const string IcerikTuru = "text/csv; charset=utf-8";

    private const char Ayrac = ';';
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static string DosyaAdi(string onEk) => $"{onEk}_{DateTime.Now:yyyy-MM-dd}.csv";

    public static byte[] Olustur<T>(IEnumerable<T> kayitlar, params (string Baslik, Func<T, object?> Deger)[] sutunlar)
    {
        var sb = new StringBuilder();

        sb.AppendLine(string.Join(Ayrac, sutunlar.Select(s => Kacir(s.Baslik))));

        foreach (var kayit in kayitlar)
            sb.AppendLine(string.Join(Ayrac, sutunlar.Select(s => Bicimle(s.Deger(kayit)))));

        var kodlama = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        return kodlama.GetPreamble().Concat(kodlama.GetBytes(sb.ToString())).ToArray();
    }

    private static string Bicimle(object? deger) => deger switch
    {
        null           => "",
        string s       => Kacir(s),
        decimal d      => d.ToString("0.00", Tr),
        double d       => d.ToString("0.##", Tr),
        DateTime t     => t.TimeOfDay == TimeSpan.Zero ? t.ToString("dd.MM.yyyy") : t.ToString("dd.MM.yyyy HH:mm"),
        TimeSpan ts    => ts.ToString(@"hh\:mm"),
        bool b         => b ? "Evet" : "Hayır",
        IFormattable f => f.ToString(null, Tr),
        _              => Kacir(deger.ToString() ?? "")
    };

    private static string Kacir(string deger)
    {
        if (deger.Length > 0 && "=+-@\t\r".Contains(deger[0]))
            deger = "'" + deger;

        bool tirnakGerekli = deger.IndexOfAny(new[] { Ayrac, '"', '\n', '\r' }) >= 0;

        return tirnakGerekli
            ? "\"" + deger.Replace("\"", "\"\"") + "\""
            : deger;
    }
}
