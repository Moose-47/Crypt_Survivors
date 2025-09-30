using UnityEngine;
using UnityEngine.InputSystem;

public enum WeaponType { Sword, Bow, Magic }

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    [Header("Player Stats")]
    [SerializeField] public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private InputSystem_Actions inputActions;
    public Animator anim;
    private SpriteRenderer sr;
    public WeaponType currentWeapon = WeaponType.Sword;

    private bool isAttacking = false;

    private PlayerCombat playerCombat;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCombat = GetComponent<PlayerCombat>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);
        inputActions.Player.Enable();
    }
    #region Input Actions
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started) isAttacking = true;
        else if (context.canceled) isAttacking = false;

    }

    public void OnSwapWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        var key = context.control.name;

        switch (key)
        {
            case "1":
                currentWeapon = WeaponType.Sword;
                Debug.Log("Sword Selected");
                break;
            case "2":
                currentWeapon = WeaponType.Bow;
                Debug.Log("Bow Selected");
                break;
            case "3":
                currentWeapon = WeaponType.Magic;
                Debug.Log("Magic Selected");
                break;
            default:
                Debug.Log("Incorrect Key Press" + key);
                break;
        }
    }
    #endregion
    void FixedUpdate()
    {
        if (GameManager.Instance.isDead)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetFloat("Speed", 0f);
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);

        if (moveInput.x > 0) sr.flipX = false;
        if (moveInput.x < 0) sr.flipX = true;

        if (isAttacking) 
        {
            switch (currentWeapon)
            {
                case WeaponType.Sword:
                    playerCombat.FireSword();
                    break;
                case WeaponType.Bow:
                    playerCombat.FireBow();
                    break;
                case WeaponType.Magic:
                    playerCombat.CastSpell();
                    break;
            }
        }
    }
}
