using Unity.VisualScripting;
using UnityEngine;

public class LightningBolt : MonoBehaviour
{
    public float duration = 0.15f;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    public void Init()
    {
        float size = GameManager.Instance.Stats.spellSize;
        transform.localScale = new Vector3(size, size, 1f);
        ScaleCollider(size);
        sndCreate.CreateSound(sndCreate.lightningSound);
        Destroy(gameObject, duration);
    }
    private void ScaleCollider(float scale)
    {
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        if (capsule != null)
        {
            capsule.size += new Vector2(scale/7, scale/6);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mage"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Lightning Bolt hit mage");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg / 3);
            sndCreate.CreateSound(sndCreate.lightnHitSound);
        }
        if (other.CompareTag("Archer"))
        {
            Debug.Log("Lightning Bolt hit Archer");
            sndCreate.CreateSound(sndCreate.magicBlockSound);
        }
        if (other.CompareTag("Knight"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Lightning Bolt hit Knight");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg);
            sndCreate.CreateSound(sndCreate.lightnHitSound);
        }
    }
}
