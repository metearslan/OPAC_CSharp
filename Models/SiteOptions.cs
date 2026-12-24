namespace OpacCsharp.Models;

/// <summary>
/// appsettings.json içindeki "Site" bölümüne karşılık gelir.
/// Tüm dış adresler buradan yönetilir; kod içinde sabit URL yoktur.
/// </summary>
public class SiteOptions
{
    public const string SectionName = "Site";

    public string KatalogBaseUrl { get; set; } = "https://katalog.yuksekihtisas.edu.tr";
    public string KutuphaneBaseUrl { get; set; } = "https://kutuphane.yuksekihtisasuniversitesi.edu.tr";
    public string UniversiteBaseUrl { get; set; } = "https://yuksekihtisas.edu.tr";
    public string AkademikArsivUrl { get; set; } = "https://acikerisim.yuksekihtisas.edu.tr";

    public string LogoUrl { get; set; } = "https://yuksekihtisas.edu.tr";

    /// <summary>"Giriş Yap" butonunun hedefi. Not: güvenlik raporu (OPAC-TASARIM-GUVENLIK.md)
    /// kullanıcı girişi için KatalogBaseUrl + "/cgi-bin/koha/opac-user.pl" önerir.</summary>
    public string GirisUrl { get; set; } = "https://katalog.yuksekihtisas.edu.tr/cgi-bin/koha/opac-user.pl";

    /// <summary>Personel (intranet) girişi — üst çubuktaki "Personel Girişi" bağlantısı.</summary>
    public string PersonelGirisUrl { get; set; } = "https://libadmin.yuksekihtisas.edu.tr";

    public string Eposta { get; set; } = "kutuphane@yuksekihtisas.edu.tr";
    public string Telefon { get; set; } = "+90 312 329 1010 - 115";
    public string TelefonUrl { get; set; } = "tel:+903123291010";

    /// <summary>Boş değilse sayfanın en üstünde sarı önizleme bandı gösterilir.</summary>
    public string PreviewBanner { get; set; } = "";

    // Türetilmiş adresler
    public string OpacSearchUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-search.pl";
    public string OpacUserUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-user.pl";
    public string OpacShelvesUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-shelves.pl";
    public string OpacAuthoritiesUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-authorities-home.pl";
    public string OpacTagsUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-tags.pl";
    public string OpacSearchHistoryUrl => $"{KatalogBaseUrl}/cgi-bin/koha/opac-search-history.pl";
    public string DilDegistirUrl => $"{KutuphaneBaseUrl}/change-lang/en";
    public string MailUrl => $"mailto:{Eposta}";

    // Kütüphane sitesi yolları
    public string OnlineVeritabanlariUrl => $"{KutuphaneBaseUrl}/e-kaynaklar/online-veritabanlari";
    public string IntihalUrl => $"{KutuphaneBaseUrl}/e-kaynaklar/intihal-veritabanlari";
    public string OduncVermeUrl => $"{KutuphaneBaseUrl}/hizmetler/odunc-verme";
    public string KullanimKurallariUrl => $"{KutuphaneBaseUrl}/hakkimizda/kutuphane-kullanim-kurallari";
    public string IletisimUrl => $"{KutuphaneBaseUrl}/yardim/iletisime-gec";
    public string DuyurularUrl => $"{KutuphaneBaseUrl}/duyurular";
    public string HakkimizdaUrl => $"{KutuphaneBaseUrl}/hakkimizda/genel-bilgiler";
    public string KutuphanelerArasiUrl => $"{KutuphaneBaseUrl}/hizmetler/kutuphanelerarasi-odunc-verme-ve-dokuman-saglama";
    public string ReferansHizmetiUrl => $"{KutuphaneBaseUrl}/hizmetler/referans-hizmeti";
    public string KaynakIstegiUrl => $"{KutuphaneBaseUrl}/hizmetler/kaynak-istegi";
    public string UzaktanErisimUrl => $"{KutuphaneBaseUrl}/Uploads/menu/5d652fcff07833f3857c42d9034e50ab.pdf";
    public string SssUrl => $"{KutuphaneBaseUrl}/yardim/sikca-sorulan-sorular";
    public string KutuphaneciyeSorunUrl => $"{KutuphaneBaseUrl}/yardim/kutuphaneciye-sorun";
}
