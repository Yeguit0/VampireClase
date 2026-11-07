using UnityEngine;
using System.Collections;

public class SpawnerEnemigos : MonoBehaviour
{
    public GameObject[] Enemies;
    public Transform[] Spawns;
    //public GameObject[] SpawnedEnemies;
    void Start()
    {
        //for(int k = 0; k < SpawnedEnemies.Length; k++)
        //{
        //    if(SpawnedEnemies[k] != null)
        //    {

        //    }
        //}
        
        for (int i = 0; i<Spawns.Length; i++)
        {
            int randomEnemy = Random.Range(0, Enemies.Length);
            GameObject enem = Instantiate(Enemies[randomEnemy], Spawns[i]);
            //SpawnedEnemies[k] = enem;
        }
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
