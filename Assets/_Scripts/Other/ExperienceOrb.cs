using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public float gatherRange = 15f;
    public float speed = 5f;
    public int xpValue = 1;
    private SoundCreate sndCreate;

    private Transform player;

    private void Start()
    {
        player = GameManager.Instance.PlayerInstance.transform;
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
        speed = GameManager.Instance.PlayerInstance.GetComponent<PlayerController>().moveSpeed + 1;
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < gatherRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.Exp += xpValue;

            sndCreate.CreateSound(sndCreate.expSound);
            Destroy(gameObject);
        }
    }
}
