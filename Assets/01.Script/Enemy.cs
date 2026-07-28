using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Enemy : MonoBehaviour
{

    

  
    



    [SerializeField] protected GameObject enemybulletPref;
    [SerializeField] public int currentHp = 3;
    [SerializeField] public int maxHp = 3;

    protected bool isDead = false;

    protected Rigidbody2D rb;

    protected Transform player;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
        }
    }

   public void TakeDamage(int dmg)
    {
        if (isDead)                   // 공격력 강화 됐을 시, 총알이 동시에 2~3개 씩 맞으면 2~3번 중복 호출되는 것을 방지.
            return;


        currentHp -= dmg;
        if (currentHp <= 0)
        {
            Die();
        }
    }

    void Die()             // 사망시 오브젝트 파괴와 아이템 드랍
    {
        if (isDead)
            return;


        isDead = true;


        Destroy(gameObject);


        ItemDrop.Instance.DropItem(transform.position);
        GameManager.instance.DieMonster();
        WaveManager.instance.EnemyDie();
    }


    void Start()
    {




    }


    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindGameObjectWithTag("Player").transform;

    }

    protected void FireBullet(Vector2 dir)
    {
        GameObject bullet = Instantiate(enemybulletPref, transform.position, Quaternion.identity);

        bullet.GetComponent<EnemyBullet>().Fire(dir);
    }

    protected void FireFanBullet(int count, float angle, Vector2 baseDir) // 부채꼴 공격 함수
    {
        int half = count / 2;

        for (int i = -half; i <= half; i++)
        {
            float rotAngle = i * angle;

            Vector2 dir = Quaternion.Euler(0, 0, rotAngle) * baseDir;

            FireBullet(dir);

        }
    }


    protected void FireTargetBullet()      // 플레이어 방향 직선 공격 함수
    {

        if (player == null)                                     // 플레이어 사망 시 부활하는 플레이어를 찾는 로직
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");   //   1. 다시 찾아서 넣어주기

            if(playerObj == null)    // 플레이어 부활 전 에러를 예방
            {
                return;
            }

            player = playerObj.transform;                                       //   2. 다시 찾아서 넣어주기

        }

        Vector2 dir = player.transform.position - transform.position;

        FireBullet(dir);
    }


    protected void FireTargetFanBullet(int count, float angle)        //   플레이어 방향 부채꼴 공격 함수
    {


        if (player == null)                                     // 플레이어 사망 시 부활하는 플레이어를 찾는 로직
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");   //   1. 다시 찾아서 넣어주기

            if (playerObj == null)    // 플레이어 부활 전 에러를 예방
            {
                return;
            }

            player = playerObj.transform;                                       //   2. 다시 찾아서 넣어주기

        }




        Vector2 baseDir = player.transform.position - transform.position;

        FireFanBullet(count, angle, baseDir);
    }

    protected void FireCircleBullet(int count)    // 원형 모양 공격 함수
    {
        float intervalAngle = 360 / count;

        for (int i = 0; i < count; i++)
        {
            float angle = i * intervalAngle;

            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.left;

            FireBullet(dir);
        }
    }



}
