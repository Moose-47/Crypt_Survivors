using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    private SoundCreate sndCreate;

    private void Awake()
    {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sndCreate.CreateSound(sndCreate.healSound);
            GameManager.Instance.CurrentHealth += 1;
            Destroy(gameObject);
        }
    }
}
