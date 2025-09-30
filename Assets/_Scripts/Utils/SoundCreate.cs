using UnityEngine;

public class SoundCreate : MonoBehaviour
{
    public GameObject expSound;
    public GameObject UpgradeSelect;
    public GameObject menuBlip;
    public GameObject deathSound;
    public GameObject playerHitSound;
    public GameObject levelUpSound;
    public GameObject healSound;
    [Space]
    public GameObject swordHit;
    public GameObject bowHit;
    public GameObject tink;
    public GameObject crisp;
    public GameObject magicBlockSound;
    [Space]
    public GameObject swordSwing;
    public GameObject lightningSound;
    public GameObject explosionSound;
    public GameObject fireSound;
    public GameObject iceSound;
    public GameObject bowSound;
    public GameObject iceHitSound;
    public GameObject fireHitSound;
    public GameObject lightnHitSound;
    [Space]
    public GameObject magicSound;
    public GameObject flailSound;

    public void CreateSound(GameObject sound) {
        Debug.Log(sound.name);
        Instantiate(sound);
    }
}
