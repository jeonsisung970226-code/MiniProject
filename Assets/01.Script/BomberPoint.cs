using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BomberPoint : MonoBehaviour
{
    [SerializeField] float ranger = 20f;                       // 레이져 사거리
    [SerializeField] Vector2 dir = Vector2.right;              // 레이져 발사 방향
    [SerializeField] LayerMask targetLayer;                   // 타겟 오브젝트 레이어

    [SerializeField] LineRenderer laserLine;           // 레이져 시각화
    [SerializeField] float fireTime;                  // 레이져 발사유지 시간

    [SerializeField] float damageDelay = 0.2f;    // 데미지가 들어가는 딜레이 시간간격
    float damagetimer;       // 시간 누적 타이머





    IEnumerator ShowLaser()
    {
        laserLine.enabled = true;           // 시각화 온

        float timer = 0f;
        while (timer < fireTime)     // 레이져 발사유지 시간동안 계속 발사
        {
            damagetimer += Time.deltaTime;


            laserLine.SetPosition(0, transform.position);    // 시작점 설정
            laserLine.SetPosition(1, (Vector2)transform.position + dir.normalized * ranger);      // 끝지점 설정   ( 현재위치 + 사거리 )

            RaycastHit2D[] hit = Physics2D.RaycastAll(transform.position, dir, ranger, targetLayer);

            foreach (RaycastHit2D hits in hit)
            {
                Enemy enemy = hits.collider.GetComponent<Enemy>();

                if(enemy != null && damagetimer > damageDelay)
                {
                    enemy.TakeDamage(5);

                    damagetimer = 0;
                }

                if(hits.collider.CompareTag("EnemyBullet"))
                {
                    Destroy(hits.collider.gameObject);
                }
            }

            timer += Time.deltaTime;
            yield return null;           
        }

        

        laserLine.enabled = false;   // 시각화 끄기
    }


    public void Fire()
    {
        StartCoroutine(ShowLaser());
    }







    void Start()
    {

    }


    void Update()
    {
        //레이져 사용

        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            if (GameManager.instance.IsBomber())
            {
                Fire();
            }

            GameManager.instance.UseBomber();

        }
    }
}
