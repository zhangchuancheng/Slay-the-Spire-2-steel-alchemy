using MegaCrit.Sts2.Core.Models;

namespace SteelAlchemy.Game;

public static class ContentModels
{
    private static readonly Dictionary<string,Type> CardTypes = typeof(ContentModels).Assembly.GetTypes()
        .Where(t=>t.Namespace=="SteelAlchemy.Game.Cards" && !t.IsAbstract).ToDictionary(t=>t.Name);
    private static readonly Dictionary<string,Type> PowerTypes = typeof(ContentModels).Assembly.GetTypes()
        .Where(t=>t.Namespace=="SteelAlchemy.Game.Powers" && !t.IsAbstract).ToDictionary(t=>t.Name);
    public static CardModel Card(string id) => ModelDb.GetById<CardModel>(ModelDb.GetId(CardTypes[id]));
    public static PowerModel Power(string id) => ModelDb.GetById<PowerModel>(ModelDb.GetId(PowerTypes[id+"Power"]));
}
