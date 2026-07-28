using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }





    [SerializeField] EnemySpawn[] enemies;

    [SerializeField] BossSpawn[] bossSpawns;
    




   [SerializeField] int currentCount = 0;     // 현재까지 생성 된 수
   [SerializeField] int maxCount1 = 15;        // 최대생성 수
   [SerializeField] int maxCount2 = 15;        // 최대생성 수
   [SerializeField] int maxCount3 = 15;        // 최대생성 수
   [SerializeField] int maxCount4 = 20;        // 최대생성 수

    [SerializeField] int currentAlive = 0;   // 현재 살아있는 수
    [SerializeField] int maxAlive = 7;      // 최대 살아있을 수 있는 수


    IEnumerator StartWave()
    {
        yield return StartCoroutine(Wave1());
        yield return StartCoroutine(Wave2());
        yield return StartCoroutine(Wave3());
        yield return StartCoroutine(Wave4());

        yield return new WaitForSeconds(5f);


        yield return StartCoroutine(BossWave());

    }
    
    IEnumerator Wave1()
    {
        while (currentCount < maxCount1)     // 총 생성 할 몬스터 수 관리
        {
            if (currentAlive < maxAlive)    // 총 살아있는 몬스터 수 관리
            {
                enemies[Random.Range(0, 5)].SpawnEnemy();

                currentCount++;
                currentAlive++;

                yield return new WaitForSeconds(2f);

            }
            else
            {
                yield return null;
            }
        }

        while(currentAlive >0)          // 현재 웨이브 몬스터가 다 죽었는지, 살았는지 확인 하고 다음 웨이브 넘어가는 로직
        {
            yield return null;
        }
    }

    IEnumerator Wave2()
    {
        currentCount = 0;

        while (currentCount < maxCount2)     // 총 생성 할 몬스터 수 관리
        {
            if (currentAlive < maxAlive)    // 총 살아있는 몬스터 수 관리
            {
                enemies[Random.Range(5, 9)].SpawnEnemy();

                currentCount++;
                currentAlive++;

                yield return new WaitForSeconds(2f);

            }
            else
            {
                yield return null;
            }
        }

        while (currentAlive > 0)          // 현재 웨이브 몬스터가 다 죽었는지, 살았는지 확인 하고 다음 웨이브 넘어가는 로직
        {
            yield return null;
        }
    }

    IEnumerator Wave3()
    {

        currentCount = 0;

        while (currentCount < maxCount3)     // 총 생성 할 몬스터 수 관리
        {
            if (currentAlive < maxAlive)    // 총 살아있는 몬스터 수 관리
            {
                enemies[Random.Range(9, 13)].SpawnEnemy();

                currentCount++;
                currentAlive++;

                yield return new WaitForSeconds(2f);

            }
            else
            {
                yield return null;
            }
        }

        while (currentAlive > 0)          // 현재 웨이브 몬스터가 다 죽었는지, 살았는지 확인 하고 다음 웨이브 넘어가는 로직
        {
            yield return null;
        }

    }
    IEnumerator Wave4()
    {
        currentCount = 0;
        

        while (currentCount < maxCount4)     // 총 생성 할 몬스터 수 관리
        {
            if (currentAlive < maxAlive)    // 총 살아있는 몬스터 수 관리
            {
                enemies[Random.Range(0,enemies.Length)].SpawnEnemy();

                currentCount++;
                currentAlive++;

                yield return new WaitForSeconds(2f);

            }
            else
            {
                yield return null;
            }
        }

        while (currentAlive > 0)          // 현재 웨이브 몬스터가 다 죽었는지, 살았는지 확인 하고 다음 웨이브 넘어가는 로직
        {
            yield return null;
        }

        Debug.Log($"생성횟수 : {currentCount}");
    }


    IEnumerator BossWave()   // 보스 생성 코루틴
    {

        bossSpawns[0].SpawnBoss();

        yield return null; 
    }








    void Start()
    {
        StartCoroutine(StartWave());
    }


    public void EnemyDie()
    {
        currentAlive--;
    }
    
    
}
