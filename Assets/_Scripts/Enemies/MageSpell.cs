using UnityEngine;

public class MageSpell : MonoBehaviour
{
    public int dmg;
    public CircleCollider2D hitbox;
    private bool hasHit = false;

    private void Awake()
    {
        hitbox = GetComponent<CircleCollider2D>();
        if (hitbox != null )
        {
            hitbox.enabled = false;
        }
        
    }

    public void EnableHitbox()
    {
        if (hitbox != null )
        {
            hitbox.enabled = true;
            hasHit = false;
        }
    }

    public void DisableHitbox()
    {
        if (hitbox != null)
        {
            hitbox.enabled = false;
        }
        Destroy(gameObject, 0.2f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(dmg);
            hasHit = true;
        }
    }
}
