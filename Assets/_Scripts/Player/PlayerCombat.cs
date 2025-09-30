using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    private SoundCreate sndCreate;
    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    #region Bow
    public GameObject bowPrefab;
    public float bowOffset = 0.5f;
    [SerializeField] private float baseBowCooldown = 1f;
    private float bowTimer = 0f;
    public void FireBow()
    {
        float atkSpd = GameManager.Instance.Stats.bowAtkSpd;
        float cooldown = baseBowCooldown / atkSpd;

        if (bowTimer <  cooldown) return;

        bowTimer = 0f;

        Vector2 direction = GetMouseDirection();
        Vector2 spawnPos = (Vector2)transform.position + direction * bowOffset;
        Quaternion rotation = Quaternion.FromToRotation(Vector3.right, direction) * Quaternion.Euler(0,0,220f);

        GameObject bow = Instantiate(bowPrefab, spawnPos, rotation);
        bow.transform.SetParent(transform, true);

        Bow bowScript = bow.GetComponent<Bow>();
        bowScript.Init(direction);
    }
    #endregion
    #region Sword
    public GameObject swordPrefab;
    public float swordOffset = 0.5f;
    [SerializeField] private float baseMeleeCooldown = 1f;
    private float meleeTimer = 0f;

    public void FireSword()
    {
        float atkSpd = GameManager.Instance.Stats.meleeAtkSpd;
        float cooldown = baseMeleeCooldown / atkSpd;
        if (meleeTimer < cooldown) return;
        meleeTimer = 0f;

        Vector2 direction = GetMouseDirection();
        Vector2 spawnPos = (Vector2)transform.position + direction * swordOffset;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        GameObject sword = Instantiate(swordPrefab, spawnPos, rotation);
        if (GameManager.Instance.CombatModifiers.slashType != CombatModifiers.SlashType.Thrust)
        { 
            sword.transform.SetParent(transform, true); 
        }

        float size = GameManager.Instance.Stats.meleeSize;
        sword.transform.localScale = new Vector3(size, size, 1f);
        BoxCollider2D box = sword.GetComponentInChildren<BoxCollider2D>();
        box.size += new Vector2(size/50, size/50);
        Sword slash = sword.GetComponent<Sword>();
        slash.Init(direction, GameManager.Instance.CombatModifiers.slashType, atkSpd);
    }
    #endregion
    #region Magic
    public GameObject fireBallPrefab;
    public GameObject lightningBoltPrefab;
    public GameObject iceShardPrefab;

    public float spellOffset = 0.5f;
    [SerializeField] private float baseSpellCooldown = 1f;
    private float spellTimer = 0f;
    public void CastSpell()
    {
        float castSpd = GameManager.Instance.Stats.castingSpd;
        float cooldown = baseSpellCooldown / castSpd;

        if (spellTimer < cooldown) return;

        spellTimer = 0f;

        Vector2 direction = GetMouseDirection();
        Vector2 spawnPos = (Vector2)transform.position + direction * spellOffset;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        switch (GameManager.Instance.CombatModifiers.spellType)
        {
            case CombatModifiers.SpellType.Fireball:
                GameObject fb = Instantiate(fireBallPrefab, spawnPos, rotation);
                fb.GetComponent<Fireball>().Init(direction);
                break;
            case CombatModifiers.SpellType.LightningBolt:
                GameObject bolt = Instantiate(lightningBoltPrefab, spawnPos, rotation);
                bolt.GetComponent<LightningBolt>().Init();
                break;
            case CombatModifiers.SpellType.IceFan:
                CastIceFan(spawnPos, direction);
                break;
        }
    }

    void CastIceFan(Vector2 spawnPos, Vector2 direction)
    {
        sndCreate.CreateSound(sndCreate.iceSound);
        float[] angles = { -20f, -10f, 0f, 10f, 20f };
        foreach (float a in angles)
        {
            Vector2 rotatedDir = RotateVector(direction, a);
            float rotAngle = Mathf.Atan2(rotatedDir.y, rotatedDir.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, rotAngle);

            GameObject shard = Instantiate(iceShardPrefab, spawnPos, rotation);
            shard.GetComponent<IceShard>().Init(rotatedDir);
        }
    }


    //Rotates a 2D vector 'v' by a given number of degrees (clockwise) and returns the rotated vector.
    //'v' = the original vector to rotate
    //'degrees' the angle in degrees by which to rotate the vector.
    Vector2 RotateVector(Vector2 v, float degrees)
    {
        //Converts degrees to radians because Mathf trig functions expect radians
        float rad = degrees * Mathf.Deg2Rad;

        //Calculates the sine and cosine of the rotation angle
        float sin = Mathf.Sin(rad);
        float cos = Mathf.Cos(rad);

        //Apply 2D rotation matrix:
        //[x'] = [cos -sin] * [x]
        //[y'] = [sin  cos]   [y]
        float rotatedX = v.x * cos - v.y * sin;
        float rotatedY = v.x * sin + v.y * cos;

        return new Vector2(rotatedX, rotatedY);
    }
    #endregion

    private Vector2 GetMouseDirection()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(screenPos);
        worldMousePos.z = 0f;

        Vector2 direction = (worldMousePos - transform.position).normalized;
        return direction;
    }
    private void Update()
    {
        meleeTimer += Time.deltaTime;
        bowTimer += Time.deltaTime;
        spellTimer += Time.deltaTime;
    }
}
