using UnityEngine;
using UnityEngine.InputSystem;

public class FirePoint : MonoBehaviour
{
    [SerializeField] GameObject bulletPref;

    
    
    
    void Start()
    {
        
    }


    void Fire()      // 공격력 강화 아이템 먹은 갯수에 따른 총알 발사 갯수 함수
    {

       int dmg = GameManager.instance.GetCurrentWeapon();

        switch (dmg)
        {
            case 1:
                {
                    Instantiate(bulletPref, transform.position, Quaternion.identity);
                    break;
                }
            case 2:
                {
                    Instantiate(bulletPref, transform.position+ new Vector3(0,0.3f,0), Quaternion.identity);
                    Instantiate(bulletPref, transform.position+ new Vector3(0,-0.3f, 0), Quaternion.identity);
                    break;
                }
            case 3:
                {
                    Instantiate(bulletPref, transform.position, Quaternion.identity);
                    Instantiate(bulletPref, transform.position + new Vector3(0,0.4f, 0), Quaternion.identity);
                    Instantiate(bulletPref, transform.position + new Vector3(0,-0.4f, 0), Quaternion.identity);
                    break;
                }
        }
    }

    
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Fire(); 
        }
    }
}
