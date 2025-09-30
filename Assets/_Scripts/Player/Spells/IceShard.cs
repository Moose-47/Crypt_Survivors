using UnityEngine;

public class IceShard : MonoBehaviour
{
    public float speed = 10f;
    public float lifespan = 2f;
    private Vector2 direction;
    private SoundCreate sndCreate;

    private void Awake() 
    {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
        Destroy(gameObject, 2.5f);
    }

    public void Init(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifespan);
        transform.right = direction;

        float size = GameManager.Instance.Stats.spellSize;
        transform.localScale = new Vector3(size, size, 1f);
        ScaleCollider(size);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }
    private void ScaleCollider(float scale)
    {
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        if (capsule != null)
        {
            capsule.size += new Vector2(scale/10, scale/15);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mage"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Ice Shard hit mage");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg / 3);
            sndCreate.CreateSound(sndCreate.iceHitSound);
        }
        if (other.CompareTag("Archer"))
        {
            Debug.Log("Ice Shard hit Archer");
            sndCreate.CreateSound(sndCreate.magicBlockSound);
        }
        if (other.CompareTag("Knight"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Ice Shard hit Knight");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg);
            sndCreate.CreateSound(sndCreate.iceHitSound);
        }
        if (other.CompareTag("Wall"))
        {
            sndCreate.CreateSound(sndCreate.iceHitSound);
            Destroy(gameObject);
        }
    }
}
