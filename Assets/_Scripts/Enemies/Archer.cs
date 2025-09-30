using System.Collections;
using UnityEngine;

public class Archer : Enemy
{
    public GameObject arrowPrefab;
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
        if (arrowPrefab == null || player == null) return;
        StartCoroutine(ArcherFire());
    }
    private IEnumerator ArcherFire()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.85f);
        Vector2 direction = (player.position - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        Vector2 arrowSpawn = transform.position;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        arrowSpawn = sr.bounds.center;
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawn, rotation);
        

        sndCreate.CreateSound(sndCreate.bowSound);
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        EArrow eArrow = arrow.GetComponent<EArrow>();
        if (rb != null)
        {
            eArrow.dmg = damage;
            float arrowSpeed = 5f;
            rb.linearVelocity = direction * arrowSpeed;
        }

    }
}
