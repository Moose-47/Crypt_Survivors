using UnityEngine;

public class DebugTestingUpgrades : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            GameManager.Instance.Exp += 33;
        }
        if (Input.GetKeyDown(KeyCode.F1))
        {
            GameManager.Instance.UpgradePlayerHealth(1);
            Debug.Log("Player Health increased by 1 to " + GameManager.Instance.MaxHealth);
        }
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("Player Health was " + GameManager.Instance.CurrentHealth);
            GameManager.Instance.CurrentHealth -= 1;
            Debug.Log("Player healed for 1, new current HP " + GameManager.Instance.CurrentHealth);
        }
        if (Input.GetKeyDown(KeyCode.F3))
        {
            GameManager.Instance.UpgradePlayerSpeed(1);
            Debug.Log("Player speed increased by 1 to " + GameManager.Instance.PlayerInstance.GetComponent<PlayerController>().moveSpeed);
        }
        if (Input.GetKeyDown(KeyCode.F4))
        {
            GameManager.Instance.UpgradeMeleeDamage(3);
            Debug.Log("Player melee attack damage increased by 3 to " + GameManager.Instance.Stats.meleeDmg);
        }
        if (Input.GetKeyDown(KeyCode.F5))
        {
            GameManager.Instance.UpgradeMeleeAttackSize(0.5f);
            Debug.Log("Player melee attack damage increased by 0.5 to " + GameManager.Instance.Stats.meleeSize);
        }
        if (Input.GetKeyDown(KeyCode.F6))
        {
            GameManager.Instance.UpgradeMeleeAttackSpeed(0.25f);
            Debug.Log("Player melee attack speed by 0.25 to " + GameManager.Instance.Stats.meleeAtkSpd);
        }
        if (Input.GetKeyDown(KeyCode.F7))
        {
            GameManager.Instance.UpgradeToSpinSlash();
            Debug.Log("Player melee attack style changed to spin slash " + GameManager.Instance.CombatModifiers.slashType);
        }
        if (Input.GetKeyDown(KeyCode.F8))
        {
            GameManager.Instance.UpgradeToThrust();
            Debug.Log("Player melee attack style changed to thrust " + GameManager.Instance.CombatModifiers.slashType);
        }
        if (Input.GetKeyDown(KeyCode.F9))
        {
            GameManager.Instance.UpgradeToSlash();
            Debug.Log("Player melee attack style changed to slash " + GameManager.Instance.CombatModifiers.slashType);
        }
        if (Input.GetKeyDown(KeyCode.F10))
        {
            GameManager.Instance.UpgradeBowBurstFire();
            Debug.Log("Player bow type changed to burst fire " + GameManager.Instance.CombatModifiers.bowFireMode);
        }
        if (Input.GetKeyDown(KeyCode.F11))
        {
            GameManager.Instance.UpgradeBowSpreadShot();
            Debug.Log("Player bow type changed to spread shot " + GameManager.Instance.CombatModifiers.bowFireMode);
        }
        if (Input.GetKeyDown(KeyCode.F12))
        {
            GameManager.Instance.UpgradeBowSpreadShotPlus();
            Debug.Log("Player bow type changed to spread shot+ " + GameManager.Instance.CombatModifiers.bowFireMode);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.UpgradeBowDamage(3);
            Debug.Log("Player bow dmg +3 " + GameManager.Instance.Stats.bowDmg);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.UpgradeArrowSpeed(0.5f);
            Debug.Log("Player arrow speed +0.5 " + GameManager.Instance.Stats.arrowSpd);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            GameManager.Instance.UpgradeBowAttackSpeed(0.2f);
            Debug.Log("Player bow atk spd +0.2 " + GameManager.Instance.Stats.bowAtkSpd);
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            GameManager.Instance.ChangeSpellFireBall();
            Debug.Log("Player spell changed to fireball " + GameManager.Instance.CombatModifiers.spellType);
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            GameManager.Instance.ChangeSpellLightningBolt();
            Debug.Log("Player spell changed to lightning bolt " + GameManager.Instance.CombatModifiers.spellType);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            GameManager.Instance.ChangeSpellIceFan();
            Debug.Log("Player spell changed to ice fan " + GameManager.Instance.CombatModifiers.spellType);
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            GameManager.Instance.UpgradeSpellDamage(3);
            Debug.Log("Player spell dmg +3 " + GameManager.Instance.Stats.spellDmg);
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            GameManager.Instance.UpgradeSpellSize(0.25f);
            Debug.Log("Player spell size +0.25 " + GameManager.Instance.Stats.spellSize);
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            GameManager.Instance.UpgradeCastingSpeed(0.2f);
            Debug.Log("Player spell casting speed +0.2 " + GameManager.Instance.Stats.castingSpd);
        }
    }
}
