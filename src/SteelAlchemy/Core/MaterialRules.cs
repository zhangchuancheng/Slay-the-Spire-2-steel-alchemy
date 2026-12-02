namespace SteelAlchemy.Core;

public readonly record struct MaterialChange(int Before, int After, int Applied);
public readonly record struct Payment(bool Paid, int Remaining, int Spent);

public static class MaterialRules
{
    public const int Maximum = 12;

    public static MaterialChange Gain(int current, int requested)
    {
        Validate(current);
        ArgumentOutOfRangeException.ThrowIfNegative(requested);
        var gain = Math.Min(requested, Maximum-current);
        return new(current, current+gain, gain);
    }

    public static Payment Pay(int current, int cost)
    {
        Validate(current);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cost);
        return current >= cost ? new(true,current-cost,cost) : new(false,current,0);
    }

    public static int Refund(int paid, int requested)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(paid);
        ArgumentOutOfRangeException.ThrowIfNegative(requested);
        return Math.Min(paid,requested);
    }

    public static bool CanRecycle(string type, bool generated) => !generated && type is "Attack" or "Skill";

    private static void Validate(int current)
    {
        if (current is < 0 or > Maximum) throw new ArgumentOutOfRangeException(nameof(current),current,"Material is outside its legal range.");
    }
}
