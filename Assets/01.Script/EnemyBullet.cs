using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float bulletSpeed = 5f;

    Vector2 dir = Vector2.left;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Destroy(gameObject, 8f);  // 8초 후에 플레이어 총알 자동삭제 

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = dir * bulletSpeed;  //왼쪽으로 발사
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    public void Fire(Vector2 direction)
    {
        dir = direction.normalized;
    }
   
}
