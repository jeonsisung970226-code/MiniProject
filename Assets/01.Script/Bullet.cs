using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float bulletSpeed = 8; 

    void Start()
    {
        rb= GetComponent<Rigidbody2D>();

        Destroy(gameObject, 8f);  // 8초 후에 플레이어 총알 자동삭제 
       
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.right * bulletSpeed;  //오른쪽으로 발사
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }

        if(collision.gameObject.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }



    void Update()
    {
        
    }
}
