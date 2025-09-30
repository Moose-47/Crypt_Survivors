using System.Collections;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 8f;
    public float travelTime = 1.5f;
    public GameObject explosionPrefab;
    private Vector2 direction;
    private SoundCreate sndCreate;

    private void Awake() 
    {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        circle.enabled = false;
    }

    public void Init(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, travelTime);

        float size = GameManager.Instance.Stats.spellSize;
        transform.localScale = new Vector3(size, size, 1f);
        StartCoroutine(ColliderOn());
        ScaleCollider(size);
        sndCreate.CreateSound(sndCreate.fireSound);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private IEnumerator ColliderOn()
    {
        yield return new WaitForSeconds(0.1f);
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        circle.enabled = true;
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
            Destroy(gameObject);
            sndCreate.CreateSound(sndCreate.fireHitSound);
        }
        if (other.CompareTag("Archer"))
        {
            Debug.Log("Fireball hit Archer");
            Destroy(gameObject);
            sndCreate.CreateSound(sndCreate.magicBlockSound);
        }
        if (other.CompareTag("Knight"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Fireball hit Knight");
            enemy.TakeDamage(GameManager.Instance.Stats.spellDmg);
            Destroy(gameObject);
            sndCreate.CreateSound(sndCreate.fireHitSound);
        }
        if (other.CompareTag("Wall"))
        {
            sndCreate.CreateSound(sndCreate.fireHitSound);
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        Explode();
    }

    void Explode()
    {
        if (explosionPrefab)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
    }
}
