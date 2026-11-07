using UnityEngine;

public class Raycast : MonoBehaviour
{
    LayerMask layer;
    void Start()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 10f, layer);
        Collider2D spherecast = Physics2D.OverlapCircle(transform.position, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * 10f);
    }
}
