using UnityEngine;

public class EArrow : MonoBehaviour
{
    public int dmg;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(dmg);
            //One shot arrow hit sound
            Destroy(gameObject);
        }
        if (other.CompareTag("Wall"))
        {
            //TINK SFX
            Destroy(gameObject);
        }
    }
}
