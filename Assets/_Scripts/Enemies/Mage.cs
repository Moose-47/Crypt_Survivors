using UnityEngine;

public class Mage : Enemy
{
    public GameObject spellPrefab;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    protected override void Start()
    {
        base.Start();
        attackRange = 5f;
        atkCooldown = 3f;
    }

    protected override void PerformAttack()
    {
        if (spellPrefab == null || player == null) return;
        anim.SetTrigger("Attack");
        Vector2 spawnPos = new Vector2(player.position.x, player.position.y - 0.5f);
        sndCreate.CreateSound(sndCreate.magicSound);
        GameObject spell = Instantiate(spellPrefab, spawnPos, Quaternion.identity);
        MageSpell mSpell = spell.GetComponent<MageSpell>();
        mSpell.dmg = damage;
    }
}
