using System.Collections;
using UnityEngine;

public class Spikes : MonoBehaviour
{
    [SerializeField] private BoxCollider2D damageCollider;
    [SerializeField] private float activeDuration = 0.1f;
    [SerializeField] private int damage = 1;

    private void Awake()
    {
        if (damageCollider != null)
            damageCollider.enabled = false;
    }

    public void ActivateDamage()
    {
        StartCoroutine(DamageRoutine());
    }

    private IEnumerator DamageRoutine()
    {
        //Spike shwing sfx
        damageCollider.enabled = true;
        yield return new WaitForSeconds(activeDuration);
        damageCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!damageCollider.enabled) return;

        if (other.CompareTag("Player"))
        {
            damageCollider.enabled = false;
            GameManager.Instance.TakeDamage(damage);
        }
    }
}
