using UnityEngine;

public class BasicMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5;
    public Transform target;

    public float radiusDetector = 3f;
    public LayerMask layerPlayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        detectPlayer();
    }

    void Move()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);
        }
    }

    void detectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(rb.position, radiusDetector, layerPlayer);
        if (player !=null)
        {
            target = player.gameObject.transform;
        }
        else
        {
            target = null;
        }
    }


}
