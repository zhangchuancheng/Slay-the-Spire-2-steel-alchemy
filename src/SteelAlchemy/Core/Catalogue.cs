using System.Reflection;
using System.Text.Json;

namespace SteelAlchemy.Core;

public sealed record EffectSpec(string Op, int[] Amount, string? Id = null, int Hits = 1, int Cap = 12, string? Condition = null);
public sealed record TransmuteSpec(int[] Cost, EffectSpec[] Effects);
public sealed record CardSpec(string Id, Dictionary<string,string> Name, int[] Cost, string Type, string Rarity,
    string Archetype, string Target, EffectSpec[] Effects, Dictionary<string,string> Description,
    TransmuteSpec? Transmute = null, bool Exhaust = false, bool Ethereal = false, bool Strike = false, bool Defend = false);
public sealed record PowerSpec(string Id, string Zh, string En, string Kind, string ZhText, string EnText);
public sealed record RelicSpec(string Id, string Rarity, string Zh, string En, string ZhText, string EnText, string Flavor);
public sealed record PotionSpec(string Id, string Rarity, string Zh, string En, string ZhText, string EnText, EffectSpec[] Effects);
public sealed record CatalogueData(CardSpec[] Cards, PowerSpec[] Powers, RelicSpec[] Relics, PotionSpec[] Potions,
    Dictionary<string,int> StartingDeck, int MaterialCap);

public static class Catalogue
{
    private static readonly CatalogueData Data = Read();
    public static readonly IReadOnlyDictionary<string,CardSpec> Cards = Data.Cards.ToDictionary(x=>x.Id);
    public static readonly IReadOnlyDictionary<string,PowerSpec> Powers = Data.Powers.ToDictionary(x=>x.Id);
    public static readonly IReadOnlyDictionary<string,RelicSpec> Relics = Data.Relics.ToDictionary(x=>x.Id);
    public static readonly IReadOnlyDictionary<string,PotionSpec> Potions = Data.Potions.ToDictionary(x=>x.Id);
    public static IReadOnlyDictionary<string,int> StartingDeck => Data.StartingDeck;
    public static int MaterialCap => Data.MaterialCap;

    private static CatalogueData Read()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SteelAlchemy.Catalogue")
            ?? throw new InvalidOperationException("Embedded SteelAlchemy catalogue is missing.");
        return JsonSerializer.Deserialize<CatalogueData>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("SteelAlchemy catalogue could not be decoded.");
    }
}
