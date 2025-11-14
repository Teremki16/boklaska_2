using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] GameObject platformPref;
    [SerializeField] GameObject coinPref;
    [SerializeField] int length = 20;
    [SerializeField] float gap = 3f;

    [SerializeField] GameObject[] bonusPlatform;

    void Start()
    {
        for (int i = 0; i < length; i++)
        {
            Vector3 pos = new Vector3(
                transform.position.x + Random.Range(-3f, 3f),
                transform.position.y + i * gap,
                transform.position.z
                );
            if (Random.Range(0,101) > 20)
            {
                Instantiate(platformPref, pos, Quaternion.identity); 

            }
            else
            {
                int randIndex = Random.Range(0, bonusPlatform.Length);
                Instantiate(bonusPlatform[randIndex], pos, Quaternion.identity);

            }
            if ( i % 5 == 0)
            {
                Instantiate( coinPref, pos + Vector3.up, Quaternion.identity );
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
