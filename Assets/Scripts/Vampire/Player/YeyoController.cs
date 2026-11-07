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
    public float speedMax = 5f;
    public float jumpForce = 10f;
    public bool isGrounded = false;
    public bool canMove = true;
    public bool canJump = true;
    public bool isDead = false;

    public Vector2 direccion = new Vector2(1, 0);

    public Animator animator;

    public SpriteRenderer sr;
    public Transform transform;

    private Vector2 moveInput;

    public Slider sliderVida;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI shieldText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
