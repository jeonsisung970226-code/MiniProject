using UnityEngine;
using System.Collections;

public class EnemySpawn : MonoBehaviour
{

    [SerializeField] GameObject enemyPref;


   
    public void SpawnEnemy()    
    {
            Instantiate(enemyPref, transform.position, Quaternion.identity);           
    }
   


    void Update()
    {

    }
}
