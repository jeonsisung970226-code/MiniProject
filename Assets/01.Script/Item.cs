using System.Collections;
using UnityEngine;

public class Item : MonoBehaviour
{

    float itemMoveSpeed = 3.5f;
    Vector3 dir;

    public enum ItemType     // 아이템 종류 나누기
    {
        Life,
        Bomber,
        Weapon
    }

    [SerializeField] ItemType type;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;
            

        switch (type)                                       // 종류별 아이템 획득
        {
            case ItemType.Life:
                {
                    Debug.Log("목숨 증가");
                    
                    GameManager.instance.AddLife();


                    break;
                }
            case ItemType.Bomber:
                {
                    Debug.Log("레이져탄 획득");

                    GameManager.instance.AddBomber();
                    break;
                }
            case ItemType.Weapon:
                {
                    Debug.Log("공격력 증가");

                    GameManager.instance.AddWeapon();
                    break;
                }
        }

        Destroy(gameObject);



    }



    void Start()
    {

        Destroy(gameObject, 3f);  //3초 후에 아이템 자동삭제
    }


    void Update()
    {
        dir = Vector3.left;                                            // 아이템 이동기능 구현
        transform.position += dir * itemMoveSpeed * Time.deltaTime;
    }
}
