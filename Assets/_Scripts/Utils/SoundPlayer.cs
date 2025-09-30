using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    private AudioSource audSou;
    void Start() {
        audSou = GetComponent<AudioSource>();
    }
    void Update() {
        if (!audSou.isPlaying) {
            Destroy(gameObject);
        }
    }
}
