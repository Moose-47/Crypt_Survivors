using UnityEngine;

public class Sword : MonoBehaviour
{
    public float swingDuration = 0.2f;

    private float startAngle;
    private float sweepAngle;
    private CombatModifiers.SlashType slashType;
    private float speed = 10f;
    private float elapsed = 0f;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    public void Init(Vector2 dir, CombatModifiers.SlashType type, float atkSpd)
    {
        slashType = type;

        switch (slashType)
        {
            case CombatModifiers.SlashType.Slash:
                startAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                sweepAngle = 120f;
                swingDuration = 0.2f / atkSpd;
                transform.rotation = Quaternion.Euler(0, 0, startAngle);
                break;
            case CombatModifiers.SlashType.Spin:
                startAngle = 0f;
                sweepAngle = 360f;
                swingDuration = 0.5f / atkSpd;
                transform.rotation = Quaternion.identity;
                break;
            case CombatModifiers.SlashType.Thrust:
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle - 45f);
                GetComponent<Rigidbody2D>().linearVelocity = dir * speed;
                Destroy(gameObject, 0.5f);
                break;
        }

        sndCreate.CreateSound(sndCreate.swordSwing);
    }

    private void Update()
    {
        if (slashType == CombatModifiers.SlashType.Thrust) return;

        elapsed += Time.deltaTime;
        
        float t = Mathf.Clamp01(elapsed / swingDuration);

        float currentAngle = startAngle + (sweepAngle * t);
        transform.rotation = Quaternion.Euler(0, 0, currentAngle);

        if (t >= 1f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mage"))
        {
            Debug.Log("Sword hit mage");

            sndCreate.CreateSound(sndCreate.tink);
        }
        if (other.CompareTag("Archer"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Sword hit Archer");
            enemy.TakeDamage(GameManager.Instance.Stats.meleeDmg);

            sndCreate.CreateSound(sndCreate.swordHit);
        }
        if (other.CompareTag("Knight"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Debug.Log("Sword hit Knight");
            enemy.TakeDamage(GameManager.Instance.Stats.meleeDmg / 3);

            sndCreate.CreateSound(sndCreate.swordHit);
        }
    }
}
