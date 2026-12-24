using Microsoft.Extensions.Options;
using OpacCsharp.Models;

namespace OpacCsharp.Services;

/// <summary>
/// OPAC ana sayfasının içeriği. Şimdilik statik örnek veri; ileride Koha REST API'si
/// (ör. /api/v1/biblios?order_by=timestamp) veya bir veritabanı ile beslenebilir.
/// </summary>
public class OpacContentService
{
    private readonly SiteOptions _site;

    public OpacContentService(IOptions<SiteOptions> site) => _site = site.Value;

    public IReadOnlyList<QuickCard> GetQuickCards() =>
    [
        new("Online Veritabanları",
            "Abone olunan veritabanlarına kampüs içi ve dışından erişim.",
            _site.OnlineVeritabanlariUrl, "database"),
        new("Akademik Arşiv",
            "Açık erişim arşivinde tez ve akademik yayınları keşfedin.",
            _site.AkademikArsivUrl, "archive"),
        new("İntihal Veritabanları",
            "Benzerlik raporu ve intihal önleme yazılımlarına erişim.",
            _site.IntihalUrl, "shield", Accent: true),
        new("Ödünç Verme",
            "Ödünç süreleri, uzatma ve iade işlemleri hakkında bilgi.",
            _site.OduncVermeUrl, "calendar"),
        new("Kullanım Kuralları",
            "Üyelik esasları, ödünç süreleri ve ceza uygulamaları.",
            _site.KullanimKurallariUrl, "doc"),
        new("İletişim",
            "Kütüphane ekibine ulaşın, sorularınızı iletin.",
            _site.IletisimUrl, "chat"),
    ];

    public IReadOnlyList<StatItem> GetStats() =>
    [
        new("4.950", "Kayıt"),
        new("8.319", "Nüsha"),
        new("10", "Kütüphane"),
        new("1.411", "Üye"),
    ];

    public IReadOnlyList<BookItem> GetNewBooks() =>
    [
        new("Hücre Kültürü ve Temel Moleküler Biyoloji Protokolleri", "Akademisyen Yayınevi", 2024, "Basılı", _site.OpacSearchUrl),
        new("Klinik Anatomi Atlası", "Nobel Tıp", 2023, "Basılı", _site.OpacSearchUrl),
        new("Sağlık Hukuku ve Etik", "Seçkin Yayıncılık", 2024, "E-Kitap", _site.OpacSearchUrl),
        new("Spor Bilimlerinde Araştırma Yöntemleri", "Gazi Kitabevi", 2023, "Basılı", _site.OpacSearchUrl),
        new("Beslenme ve Diyetetik Temel İlkeler", "Hatiboğlu", 2024, "Basılı", _site.OpacSearchUrl),
    ];

    public IReadOnlyList<LinkItem> GetHeroLinks() =>
    [
        new("Gelişmiş Arama", _site.OpacSearchUrl),
        new("Otorite Arama", _site.OpacAuthoritiesUrl),
        new("Etiket Bulutu", _site.OpacTagsUrl),
        new("Arama Geçmişi", _site.OpacSearchHistoryUrl),
    ];

    public IReadOnlyList<LinkItem> GetFooterCatalogLinks() =>
    [
        new("Basit Arama", _site.OpacSearchUrl),
        new("Gelişmiş Arama", _site.OpacSearchUrl),
        new("Otorite Arama", _site.OpacAuthoritiesUrl),
        new("Etiket Bulutu", _site.OpacTagsUrl),
    ];

    public IReadOnlyList<LinkItem> GetFooterServiceLinks() =>
    [
        new("Online Veritabanları", _site.OnlineVeritabanlariUrl),
        new("İntihal Veritabanları", _site.IntihalUrl),
        new("Kütüphanelerarası Ödünç", _site.KutuphanelerArasiUrl),
        new("Referans Hizmeti", _site.ReferansHizmetiUrl),
        new("Kaynak İsteği", _site.KaynakIstegiUrl),
        new("Uzaktan Erişim (Proxy)", _site.UzaktanErisimUrl),
    ];

    public IReadOnlyList<LinkItem> GetFooterContactLinks() =>
    [
        new("Sıkça Sorulan Sorular", _site.SssUrl),
        new("Kütüphaneciye Sorun", _site.KutuphaneciyeSorunUrl),
    ];
}
