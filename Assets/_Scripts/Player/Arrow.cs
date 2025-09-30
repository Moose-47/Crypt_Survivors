using UnityEngine;

public class Arrow : MonoBehaviour
{
    private Vector2 moveDir;
    private float speed;
    private int piercedTargets = 0;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    public void Init(Vector2 direction)
    {
        moveDir = direction.normalized;
        speed = GameManager.Instance.Stats.arrowSpd;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Destroy(gameObject, 3f);
        transform.rotation = Quaternion.Euler(0, 0, angle - 45f);
    }

    private void Update()
    {
        transform.position += (Vector3)(moveDir * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mage"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Arrow hit mage");
            enemy.TakeDamage(GameManager.Instance.Stats.bowDmg);
            sndCreate.CreateSound(sndCreate.bowHit);
            piercedTargets++;
        }
        if (other.CompareTag("Archer"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Arrow hit Archer");
            enemy.TakeDamage(GameManager.Instance.Stats.bowDmg / 3);
            sndCreate.CreateSound(sndCreate.bowHit);
            piercedTargets++;
        }
        if (other.CompareTag("Knight"))
        {
            Debug.Log("Arrow hit Knight");
            sndCreate.CreateSound(sndCreate.tink);
            piercedTargets++;
        }
        if (other.CompareTag("Wall"))
        {
            sndCreate.CreateSound(sndCreate.tink);
            Destroy(gameObject);
        }
        if (piercedTargets > GameManager.Instance.Stats.pierceCount)
        {
            Destroy(gameObject);
        }
    }
}
