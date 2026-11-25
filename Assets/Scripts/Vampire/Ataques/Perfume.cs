using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Perfume : MonoBehaviour
{
    [SerializeField] float damage = 10f;
    [SerializeField] float tiempo = 0.5f;
    [SerializeField] Vector2 range = new Vector2(10f, 10f);
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] YeyoController playerController;


    bool isAtacking = false;
    Vector2 attackPosition;
    Vector2 attackDirection;

    void Start()
    {
        playerController = GetComponent<YeyoController>();
        StartCoroutine(Autoataque());
    }

    void Update()
    {

    }

    public void Attack()
    {
        attackDirection = playerController.direccion;
        isAtacking = true;

        StartCoroutine(Atacada());
    }

    private void OnDrawGizmos()
    {
        if (isAtacking)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + new Vector3(attackDirection.x, 0f, 0f), range);
        }
    }

    IEnumerator Autoataque()
    {
        yield return new WaitForSeconds(tiempo);
        Attack();
    }

    IEnumerator Atacada()
    {
        HashSet<GreenSlime> enemigosGolpeados = new HashSet<GreenSlime>();

        float timer = 0f;

        while (timer < tiempo)
        {
            Vector2 attackPosition = transform.position + new Vector3(attackDirection.x, 0f, 0f);

            Collider2D[] hit = Physics2D.OverlapBoxAll(attackPosition, range, 0f, enemyLayer);

            for (int i = 0; i < hit.Length; i++)
            {
                GreenSlime enemy = hit[i].GetComponent<GreenSlime>();

                if (enemy != null && enemigosGolpeados.Add(enemy))
                {
                    enemy.Damage(damage);
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        isAtacking = false;
        StartCoroutine(Autoataque());
    }
}
