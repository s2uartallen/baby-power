using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private Weapon equippedWeapon;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameManager.Instance.OnWeaponChanged += OnWeaponEquipped;
    }

    private void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void HandleInput()
    {
        movementInput.x = Input.GetAxis("Horizontal");
        movementInput.y = Input.GetAxis("Vertical");

        if (Input.GetMouseButtonDown(0)) // Left click to attack
        {
            FireWeapon();
        }

        if (Input.GetKeyDown(KeyCode.E)) // Open shop
        {
            ShopManager.Instance.OpenShop();
        }
    }

    private void Move()
    {
        rb.velocity = movementInput.normalized * moveSpeed;
    }

    private void FireWeapon()
    {
        if (equippedWeapon != null)
        {
            equippedWeapon.Use();
            // Add actual firing logic here
        }
    }

    private void OnWeaponEquipped(Weapon weapon)
    {
        equippedWeapon = weapon;
    }
}
