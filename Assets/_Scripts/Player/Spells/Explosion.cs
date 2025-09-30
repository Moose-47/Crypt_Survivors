using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float duration = 0.3f;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    private void Start()
    {
        float size = GameManager.Instance.Stats.spellSize;
        transform.localScale = new Vector3(size, size, 1f);
        ScaleCollider(size);
        sndCreate.CreateSound(sndCreate.explosionSound);
        Destroy(gameObject, duration);
    }
    private void ScaleCollider(float scale)
    {
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            circle.radius += scale/200;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mage"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Fireball hit mage");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg / 3);

            sndCreate.CreateSound(sndCreate.fireHitSound);
        }
        if (other.CompareTag("Archer"))
        {
            Debug.Log("Fireball hit Archer");

            sndCreate.CreateSound(sndCreate.magicBlockSound);
        }
        if (other.CompareTag("Knight"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Fireball hit Knight");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg);

            sndCreate.CreateSound(sndCreate.fireHitSound);
        }
    }
}
