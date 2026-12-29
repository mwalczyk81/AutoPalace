namespace AutoPalace.Engine;

/// <summary>Whether a Lust on a boss still pays: transforming and putting its stacks up takes about 15 seconds.</summary>
public static class LustRule
{
    public const double Pays = 20;

    /// <summary>The boss lasts long enough at the pace so far. One held back by dodging went off with Gudanna at under 1%.</summary>
    public static bool Worth(float bossHp, double fightSeconds) => LastPhaseRule.SecondsTo(bossHp, fightSeconds, 0f) >= Pays;
}
