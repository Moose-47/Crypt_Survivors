using System.Collections;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(Seeker), typeof(AIPath))]
public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int currentHealth;
    public int damage = 1;
    public float moveSpeed = 2f;

    [Header("Attack Settings")]
    public float attackRange = 5f;
    public float atkCooldown = 2f;

    [Header("Exp Prefab")]
    [SerializeField] private GameObject xpPrefab;
    [Header("Health Pickup Prefab")]
    [SerializeField] private GameObject healthPickupPrefab;
    [Range(0f, 1f)] public float healthDropChance = 0.1f;

    protected float attackTimer = 0f;
    protected Transform player;

    private AIPath path;
    public Animator anim;
    private bool isDead = false;

    public int scoreGiven = 0;
    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
        currentHealth = GameManager.Instance.enemyHealth;

        path = GetComponent<AIPath>();
        path.maxSpeed = moveSpeed;
        path.enabled = true;
        path.orientation = OrientationMode.YAxisForward;
        path.enableRotation = false;
    }

    protected virtual void Update()
    {
        if (player == null || isDead || GameManager.Instance.isDead)
        {
            path.enabled = false;
            return;
        }

        attackTimer += Time.deltaTime;

        Vector2 selfPos = transform.position;
        if (CompareTag("Knight"))
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            selfPos = sr.bounds.center;
        }

        float distance = Vector2.Distance(selfPos, player.transform.position);

        if (distance <= attackRange && attackTimer >= atkCooldown)
        {
            attackTimer = 0f;
            PerformAttack();

            if (!CompareTag("Knight")) path.enabled = false;
            
        }
        else if (distance > attackRange)
        {
            path.enabled = true;
            if (path.enabled && path.desiredVelocity.x != 0)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Sign(path.desiredVelocity.x) * Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
            path.destination = player.position;
        }
    }

    protected virtual void PerformAttack() { }

    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth > 0) anim.SetTrigger("Hurt"); 
        
        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        capsule.enabled = false;
        rb.simulated = false;

        anim.SetTrigger("Death");
        isDead = true;

        path.enabled = false;

        GameManager.Instance.Score += scoreGiven;

        Instantiate(xpPrefab, transform.position, Quaternion.identity);

        if (Random.value <= healthDropChance && healthPickupPrefab != null)
        {
            Instantiate(healthPickupPrefab, transform.position, Quaternion.identity);
        }
        StartCoroutine(WaitForDeathAnimation());
    }

    private IEnumerator WaitForDeathAnimation()
    {
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Death"));

        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);
        Destroy(gameObject);
    }
}
