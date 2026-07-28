using UnityEngine;
using System.Collections;
public class DownMonster : Enemy
{
    

    [SerializeField] float moveSpeed = 3f;
    Vector2 dir = Vector2.up;
    Vector2 startPos;
    [SerializeField] float distance;

  

    bool isAttack = false;
    void Start()
    {
      
        startPos = rb.position;
    }


    

    IEnumerator Attack()
    {

        while (true)
        {
            FireCircleBullet(30);
            yield return new WaitForSeconds(3f);
        }
    }

    private void FixedUpdate()
    {
        if (Vector2.Distance(startPos, rb.position) < distance)        //처음 일정거리 이동기능 구현
        {
            rb.linearVelocity = dir * moveSpeed;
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
}
