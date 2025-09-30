using UnityEngine;

[System.Serializable]
public class CombatStats
{
    public float meleeAtkSpd = 1f;
    public float meleeSize = 1f;
    public int meleeDmg = 3;

    public float bowAtkSpd = 1f;
    public float arrowSpd = 5f;
    public int bowDmg = 3;
    public int pierceCount = 0;

    public float castingSpd = 1f;
    public float spellSize = 1f;
    public int spellDmg = 3;
}
[System.Serializable]
public class CombatModifiers
{
    public BowFireMode bowFireMode = BowFireMode.Single;
    public SpellType spellType = SpellType.Fireball;
    public SlashType slashType = SlashType.Slash;
    public enum BowFireMode
    {
        Single = 0,
        Spread3 = 1,
        Spread5 = 2,
        Burst = 3
    }

    public enum SpellType
    {
        Fireball = 0,
        LightningBolt = 1,
        IceFan = 2
    }

    public enum SlashType
    {
        Slash = 0,
        Spin = 1,
        Thrust = 2
    }
}

