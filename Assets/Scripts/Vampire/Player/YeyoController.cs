using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class YeyoController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float vida;
    public float vidaMax;
    public float shield;
    public float shieldMax;
    public int coins = 0;
    public float enemyDam = 10f;
    public float speed = 5f;
    public bool canMove = true;
    public bool isDead = false;

    public Vector2 direccion = new Vector2(1, 0);

    public Animator animator;

    private Vector2 moveInput;

    public Image barraVida;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI shieldText;
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        vida = vidaMax;
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("X", rb.linearVelocity.x);
        animator.SetFloat("Y", rb.linearVelocity.y);

        barraVida.fillAmount = vida / vidaMax;

        if(vida > vidaMax)
        {
            vida = vidaMax;
        }

        if(vida < 0)
        {
            canMove = false;
        }

    }

    private void FixedUpdate()
    {
        Vector2 movement = moveInput * speed;
        rb.linearVelocity = movement;

        if (rb.linearVelocity.x > 0.1f)
        {
            direccion = Vector2.right;
        }
        else if (rb.linearVelocity.x < -0.1f)
        {
            direccion = Vector2.left;
        }
        else if (rb.linearVelocity.y > 0.1f)
        {
            direccion = Vector2.up;
        }
        else if (rb.linearVelocity.y < -0.1f)
        {
            direccion = Vector2.down;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (canMove)
        {
            moveInput = context.ReadValue<Vector2>();
        }
    }
}
