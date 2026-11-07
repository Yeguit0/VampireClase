using UnityEngine;

public class While : MonoBehaviour
{
    public int num = 0;

    public int[] array = new int[5];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        for (int i = 0; i < array.Length; i++) //es par ggs
        {
            array[i] = Random.Range(0, 10);
            if (array[i] % 2 == 0)
            {
                Debug.Log("Ggs friend, es par " + array[i]);
            }
        }




            //for (int i=0; i<array.Length; i++)  //fibonacho
            //{
            //    if(i<2)
            //    {
            //        if (i == 0)
            //        {
            //            array[i] = 0;
            //        }
            //        if (i == 1)
            //        {
            //            array[i] = 1;
            //        }
            //    }
            //    else
            //    {
            //        array[i] = array[i - 1] + array[i - 2];
            //    }

            //}


            //for(int i = 0;  i < array.Length; i++)
            //{
            //    array[i] = Random.Range(0,10);
            //}

            //int num = Random.Range(0,20);

            //while(num<10)
            //{
            //    Debug.Log("Numero: "+ num);
            //    num++;
            //}

            //do
            //{
            //    Debug.Log("Numero: " + num);
            //    num++;
            //} while (num < 10);

            int randomBullet = Random.Range(0, 10);
        Debug.Log(randomBullet);

        for (int i = 0; i < randomBullet; i++)
        {
            Debug.Log(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
