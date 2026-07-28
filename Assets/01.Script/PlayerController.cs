using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    

    Rigidbody2D rb;


    Vector2 dir;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        dir = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed)
            dir += Vector2.up;
        if (Keyboard.current.leftArrowKey.isPressed)
            dir += Vector2.left;
        if (Keyboard.current.rightArrowKey.isPressed)
            dir += Vector2.right;
        if (Keyboard.current.downArrowKey.isPressed)
            dir += Vector2.down;

        dir = dir.normalized;


        // 게임 일시정지/다시진행 기능

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            GameManager.instance.GamePuse();
        }
        
        if(Keyboard.current.enterKey.wasPressedThisFrame)
        {
            GameManager.instance.GameRestart();
        }

        
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = dir * moveSpeed;
    }

    public void OnTriggerEnter2D(Collider2D collision)  // 공격 당했을 시 사망처리와 부활처리 
    {
        if(collision.gameObject.CompareTag("EnemyBullet"))
        {
            Destroy(gameObject);
            GameManager.instance.ReStartCoroutine();
        }
    }


    

}


