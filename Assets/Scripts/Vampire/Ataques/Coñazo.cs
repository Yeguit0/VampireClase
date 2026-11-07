using UnityEngine;
using System.Collections;

public class Coñazo : MonoBehaviour
{
    [SerializeField] float damage = 10f;
    [SerializeField] float tiempo = 0.5f;
    [SerializeField] Vector2 range = new Vector2(10f,10f);
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] PlayerController playerController;

    bool isAtacking = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponent<PlayerController>();
        StartCoroutine(Autoataque());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Attack()
    {
        Collider2D[] hit = Physics2D.OverlapBoxAll(transform.position + (Vector3)playerController.direccion, range, 0f, enemyLayer);
        isAtacking = true;
        StartCoroutine(Atacada());

        for(int i = 0; i < hit.Length; i++)
        {
            hit[i].GetComponent<GreenSlime>().Damage(damage);
        }
    }

    private void OnDrawGizmos()
    {
        if(isAtacking) 
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + (Vector3)playerController.direccion, range);
        }
    }

    IEnumerator Autoataque()
    {
        yield return new WaitForSeconds(tiempo);
        Attack();
    }

    IEnumerator Atacada()
    {
        yield return new WaitForSeconds(tiempo);
        isAtacking=false;
        StartCoroutine(Autoataque());
    }
}
