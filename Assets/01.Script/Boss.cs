using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : Enemy
{
    [SerializeField] float moveSpeed;
    Vector2 moveDir = Vector2.left;
    Vector2 startPos;
    [SerializeField] float distance;
    bool isAttack = false;

   
    
    

    void Start()
    {
        startPos = rb.position;

        UIManager.Instance.CreateBossHpBar(this);
        
    }


    private void FixedUpdate()
    {
        if (Vector2.Distance(startPos, rb.position) < distance)        //처음 일정거리 이동기능 구현
        {
            rb.linearVelocity = moveDir * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;

            if (!isAttack)                                // 한번만 실행 시키려고 처음 값을 false 로 설정
            {
                isAttack = true;
                StartCoroutine(Attack());
            }
        }
    }


    IEnumerator Attack()     // 보스 몬스터 공격 패턴 코루틴
    {

        while (true)
        {

            FireBullet(Vector2.left);

            yield return new WaitForSeconds(3f);

            FireTargetBullet();

            yield return new WaitForSeconds(3f);

            FireTargetFanBullet(3, 15);

            yield return new WaitForSeconds(3f);

        }
    }
}
