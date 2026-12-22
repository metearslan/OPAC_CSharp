using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using OpacCsharp.Models;
using OpacCsharp.Services;

namespace OpacCsharp.Pages;

public class IndexModel : PageModel
{
    private readonly OpacContentService _content;

    public IndexModel(OpacContentService content, IOptions<SiteOptions> site)
    {
        _content = content;
        Site = site.Value;
    }

    public SiteOptions Site { get; }

    public IReadOnlyList<QuickCard> Cards => _content.GetQuickCards();
    public IReadOnlyList<StatItem> Stats => _content.GetStats();
    public IReadOnlyList<BookItem> NewBooks => _content.GetNewBooks();
    public IReadOnlyList<LinkItem> HeroLinks => _content.GetHeroLinks();

    public string NoticeTitle => "Güncel duyurular";
    public string NoticeText => "Deneme erişimleri, eğitimler ve kütüphane haberleri için duyurular sayfasını takip edin.";

    public void OnGet()
    {
        ViewData["Title"] = "Kütüphane Kataloğu";
        ViewData["ActiveNav"] = "Katalog";
    }
}
