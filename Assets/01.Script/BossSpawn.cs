using UnityEngine;

public class BossSpawn : MonoBehaviour
{

    [SerializeField] GameObject boss;



    void Start()
    {
       
    }

    public void SpawnBoss()
    {
        Instantiate(boss, transform.position, Quaternion.identity);
    }
    
}
