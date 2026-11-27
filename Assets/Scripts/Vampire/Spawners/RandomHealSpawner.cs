using UnityEngine;

public class RandomHealSpawner : MonoBehaviour
{
    public GameObject[] healPrefab;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnRandomHeal()
    {
        int randomHeal = Random.Range(0, 2);

        if(randomHeal == 0)
        {
            Instantiate(healPrefab[0], transform.position, Quaternion.identity);
        }
        else if(randomHeal == 1)
        {
            Instantiate(healPrefab[1], transform.position, Quaternion.identity);
        }
        else if(randomHeal == 2)
        {
            Instantiate(healPrefab[2], transform.position, Quaternion.identity);
        }
    }
}
