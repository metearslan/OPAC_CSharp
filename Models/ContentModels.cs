namespace OpacCsharp.Models;

/// <summary>Hızlı Erişim kartı. <see cref="Icon"/> değeri Shared/_CardIcon.cshtml içindeki anahtardır.</summary>
public record QuickCard(string Title, string Description, string Url, string Icon, bool Accent = false);

public record StatItem(string Value, string Label);

public record BookItem(string Title, string Publisher, int Year, string Tag, string Url);

public record LinkItem(string Text, string Url);
