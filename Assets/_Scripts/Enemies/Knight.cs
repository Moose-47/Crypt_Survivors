using System.Collections;
using UnityEngine;

public class Knight : Enemy
{
    private CapsuleCollider2D hitCircle;
    private SoundCreate sndCreate;

    private void Awake() 
    {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }
    protected override void Start()
    {
        base.Start();
        hitCircle = GetComponent<CapsuleCollider2D>();
        hitCircle.enabled = false;
        attackRange = 1.5f;
        atkCooldown = 0.75f;
        moveSpeed = GameManager.Instance.PlayerInstance.GetComponent<PlayerController>().moveSpeed;
    }

    protected override void PerformAttack()
    {
        if (player == null) return;

        StartCoroutine(MeleeAttack());
    }

    IEnumerator MeleeAttack()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.4f);

        sndCreate.CreateSound(sndCreate.flailSound);
        hitCircle.enabled = true;

        Collider2D[] hits = Physics2D.OverlapCapsuleAll((Vector2)transform.position + hitCircle.offset, hitCircle.size,                                    
            hitCircle.direction == CapsuleDirection2D.Vertical ? CapsuleDirection2D.Vertical : CapsuleDirection2D.Horizontal,0f);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                GameManager.Instance.TakeDamage(damage);
                hitCircle.enabled = false;
                break;
            }
        }

        yield return new WaitForSeconds(0.25f);

        hitCircle.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            hitCircle.enabled = false;
            GameManager.Instance.TakeDamage(damage);
        }      
    }
}
