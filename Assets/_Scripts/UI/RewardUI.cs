using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using System.Collections;

public class RewardUI : MonoBehaviour
{
    [System.Serializable]
    public class Upgrade
    {
        public string name;
        public string description;
        public Color buttonColor;
        public float weight = 1f;
        public System.Action applyUpgrade;
    }

    public Button[] optionButtons;
    public TextMeshProUGUI[] optionTitles;
    public TextMeshProUGUI[] optionDescriptions;

    private List<Upgrade> allUpgrades;
    private SoundCreate sndCreate;
    private void Awake()
    {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();

        allUpgrades = new List<Upgrade> {
#region Melee Upgrades
            new Upgrade {
                name = "Melee Damage+",
                description = "Increases your melee damage.",
                applyUpgrade = () => GameManager.Instance.UpgradeMeleeDamage(3),
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "Melee Attack Speed+",
                description = "Increases the rate at which you can attack with your sword.",
                applyUpgrade = () => GameManager.Instance.UpgradeMeleeAttackSpeed(0.2f),
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 4f
            },
            new Upgrade {
                name = "Sword Size+",
                description = "Increases the size of your sword.",
                applyUpgrade = () => GameManager.Instance.UpgradeMeleeAttackSize(0.5f),
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 5f
            },
            new Upgrade{
                name = "Spin Slash",
                description = "Change your sword style to spin slash, if it is already spin slash, upgrade all melee stats.",
                applyUpgrade = () =>
                        {
                    if (GameManager.Instance.CombatModifiers.slashType != CombatModifiers.SlashType.Spin)
                    {
                        GameManager.Instance.UpgradeToSpinSlash();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeMeleeDamage(3);
                        GameManager.Instance.UpgradeMeleeAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeMeleeAttackSize(0.5f);
                    }
                },
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 3f
            },
            new Upgrade{
                name = "Thrust",
                description = "Change your sword style to thrust, if it is already thrust, upgrade all melee stats.",
                applyUpgrade = () =>
                                        {
                    if (GameManager.Instance.CombatModifiers.slashType != CombatModifiers.SlashType.Thrust)
                    {
                        GameManager.Instance.UpgradeToThrust();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeMeleeDamage(3);
                        GameManager.Instance.UpgradeMeleeAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeMeleeAttackSize(0.5f);
                    }
                },
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 3f
            },
            new Upgrade{
                name = "Slash",
                description = "Change your sword style to slash, if it is already slash, upgrade all melee stats.",
                applyUpgrade = () =>
                                        {
                    if (GameManager.Instance.CombatModifiers.slashType != CombatModifiers.SlashType.Slash)
                    {
                        GameManager.Instance.UpgradeToSlash();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeMeleeDamage(3);
                        GameManager.Instance.UpgradeMeleeAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeMeleeAttackSize(0.5f);
                    }
                },
                buttonColor = new Color(49f / 255f, 196f / 255f, 243f / 255f, 1f),
                weight = 3f
            },
            #endregion
#region Bow Upgrades
            new Upgrade {
                name = "Bow Attack Speed+",
                description = "Increase the rate at which you can attack with your bow.",
                applyUpgrade = () => GameManager.Instance.UpgradeBowAttackSpeed(0.2f),
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 4f
            },
            new Upgrade {
                name = "Bow Damage+",
                description = "Increases the damage your arrows inflict.",
                applyUpgrade = () => GameManager.Instance.UpgradeBowDamage(3),
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "Arrow Speed+",
                description = "Increases the rate at which your arrows travel.",
                applyUpgrade = () => GameManager.Instance.UpgradeArrowSpeed(0.5f),
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 3f
            },
            new Upgrade {
                name = "Pierce+",
                description = "Increase the number of targets your arrows will pierce",
                applyUpgrade = () => GameManager.Instance.UpgradeBowPierce(),
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 1.5f
            },
            new Upgrade {
                name = "Burst Fire",
                description = "Change your bows firemode to burst fire, if your firemode is already burstfire, upgrade all bow stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.bowFireMode != CombatModifiers.BowFireMode.Burst)
                    {
                        GameManager.Instance.UpgradeBowBurstFire();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeBowDamage(3);
                        GameManager.Instance.UpgradeBowAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeArrowSpeed(0.5f);
                    }
                },
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "SpreadShot",
                description = "Change your bows firemode to spreadshot, if your firemode is already spreadshot, upgrade all bow stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.bowFireMode != CombatModifiers.BowFireMode.Spread3)
                    {
                        GameManager.Instance.UpgradeBowSpreadShot();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeBowDamage(3);
                        GameManager.Instance.UpgradeBowAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeArrowSpeed(0.5f);
                    }
                },
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 1f
            },
            new Upgrade {
                name = "SpreadShot+",
                description = "Change your bows firemode to spreadshot+, if your firemode is already spreadshot+, upgrade all bow stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.bowFireMode != CombatModifiers.BowFireMode.Spread5)
                    {
                        GameManager.Instance.UpgradeBowSpreadShotPlus();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeBowDamage(3);
                        GameManager.Instance.UpgradeBowAttackSpeed(0.2f);
                        GameManager.Instance.UpgradeArrowSpeed(0.5f);
                    }
                },
                buttonColor = new Color(66f / 255f, 226f / 255f, 22f / 255f, 1f),
                weight = 0.5f
            },
            #endregion
#region Spell Upgrades
            new Upgrade {
                name = "Casting Speed+",
                description = "Increases the rate at which spells can be cast.",
                applyUpgrade = () => GameManager.Instance.UpgradeCastingSpeed(0.2f),
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 4f
            },
            new Upgrade {
                name = "Spell Damage+",
                description = "Increases the damage of your spell.",
                applyUpgrade = () => GameManager.Instance.UpgradeSpellDamage(3),
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "Spell Size+",
                description = "Increases the size of your spell.",
                applyUpgrade = () => GameManager.Instance.UpgradeSpellSize(0.25f),
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 3f
            },
            new Upgrade {
                name = "Lightning Bolt",
                description = "Changes current spell to Lightning Bolt, if current spell is already Lightning Bolt, upgrade all spell stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.spellType != CombatModifiers.SpellType.LightningBolt)
                    {
                        GameManager.Instance.ChangeSpellLightningBolt();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeSpellDamage(3);
                        GameManager.Instance.UpgradeSpellSize(0.25f);
                        GameManager.Instance.UpgradeCastingSpeed(0.2f);
                    }
                },
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 1f
            },
            new Upgrade {
                name = "Ice Fan",
                description = "Changes current spell to Ice Fan, if current spell is already Ice Fan, upgrade all spell stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.spellType != CombatModifiers.SpellType.IceFan)
                    {
                        GameManager.Instance.ChangeSpellIceFan();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeSpellDamage(3);
                        GameManager.Instance.UpgradeSpellSize(0.25f);
                        GameManager.Instance.UpgradeCastingSpeed(0.2f);
                    }
                },
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 1f
            },
            new Upgrade {
                name = "Fireball",
                description = "Changes current spell to Fireball, if current spell is already Fireball, upgrade all spell stats.",
                applyUpgrade = () =>
                {
                    if (GameManager.Instance.CombatModifiers.spellType != CombatModifiers.SpellType.Fireball)
                    {
                        GameManager.Instance.ChangeSpellFireBall();
                    }
                    else
                    {
                        GameManager.Instance.UpgradeSpellDamage(3);
                        GameManager.Instance.UpgradeSpellSize(0.25f);
                        GameManager.Instance.UpgradeCastingSpeed(0.2f);
                    }
                },
                buttonColor = new Color(127f / 255f, 40f / 255f, 190f / 255f, 1f),
                weight = 1f
            },
            #endregion
#region Player Upgrades
            new Upgrade {
                name = "Move Speed+",
                description = "Increase your movement speed.",
                applyUpgrade = () => GameManager.Instance.UpgradePlayerSpeed(1),
                buttonColor = new Color(181f / 255f, 67f / 255f, 54f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "Health+",
                description = "Increase your maximum health.",
                applyUpgrade = () => GameManager.Instance.UpgradePlayerHealth(1),
                buttonColor = new Color(181f / 255f, 67f / 255f, 54f / 255f, 1f),
                weight = 2f
            },
            new Upgrade {
                name = "Heal",
                description = "Fully heal yourself.",
                applyUpgrade = () => GameManager.Instance.HealPlayer(),
                buttonColor = new Color(181f / 255f, 67f / 255f, 54f / 255f, 1f),
                weight = 7f
            }
#endregion
        };
    }

    private void Start()
    {
        var chosen = GetWeightedUpgrades(allUpgrades, 3);
        
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            var upgrade = chosen[i];

            optionTitles[i].text = upgrade.name;
            optionDescriptions[i].text = upgrade.description;

            var button = optionButtons[i];
            Image image = button.GetComponent<Image>();
            image.color = upgrade.buttonColor;


            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Apply(upgrade));
            optionButtons[i].onClick.AddListener(() => sndCreate.CreateSound(sndCreate.UpgradeSelect));
            button.interactable = false;
        }
        StartCoroutine(EnableButtons(0.3f));
    }
    private IEnumerator EnableButtons(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        foreach (var button in optionButtons)
        {
            button.interactable = true;
        }
    }
    void Apply(Upgrade upgrade)
    {
        upgrade.applyUpgrade?.Invoke();
        Time.timeScale = 1f;
        Destroy(transform.parent.gameObject);
    }
    private List<Upgrade> GetWeightedUpgrades(List<Upgrade> upgrades, int count)
    {
        var selected = new List<Upgrade>();
        var pool = new List<Upgrade>(upgrades);

        for (int i = 0; i < count; i++)
        {
            float totalWeight = pool.Sum(upg => upg.weight);
            float r = Random.Range(0f, totalWeight);
            float running = 0f;

            foreach (var upg in pool)
            {
                running += upg.weight;
                if (r <= running)
                {
                    selected.Add(upg);
                    pool.Remove(upg);
                    break;
                }
            }
        }
        return selected;
    }

}
