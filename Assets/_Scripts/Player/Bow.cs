using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class Bow : MonoBehaviour
{
    [Header("Bow Settings")]
    public float timeToDespawn = 0.5f;
    public GameObject arrowPrefab;
    public Transform firePoint;
    private SoundCreate sndCreate;

    private void Awake() {
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    public void Init(Vector2 direction)
    {
        //transform.right = direction;
        FireArrows(direction);
        sndCreate.CreateSound(sndCreate.bowSound);
        Destroy(gameObject, timeToDespawn);
    }

    public void FireArrows(Vector2 dir)
    {
        var mode = GameManager.Instance.CombatModifiers.bowFireMode;

        switch (mode)
        {
            case CombatModifiers.BowFireMode.Single:
                FireArrow(dir);
                break;
            case CombatModifiers.BowFireMode.Spread3:
                FireArrow(dir);
                FireArrow(RotateVector(dir, 15));
                FireArrow(RotateVector(dir, -15));
                break;
            case CombatModifiers.BowFireMode.Spread5:
                FireArrow(dir);
                FireArrow(RotateVector(dir, 10));
                FireArrow(RotateVector(dir, -10));
                FireArrow(RotateVector(dir, 20));
                FireArrow(RotateVector(dir, -20));
                break;
            case CombatModifiers.BowFireMode.Burst:
                StartCoroutine(BurstFire(dir));
                break;
        }
    }

    void FireArrow(Vector2 direction)
    {
        GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);

        Arrow arrowScript = arrow.GetComponent<Arrow>();
        arrowScript.Init(direction);
    }

    IEnumerator BurstFire(Vector2 dir)
    {
        for (int i = 0; i < 3; i++)
        {
            FireArrow(dir);
            yield return new WaitForSeconds(0.2f);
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
}

