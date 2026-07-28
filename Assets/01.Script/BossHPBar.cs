using UnityEngine;
using UnityEngine.UI;


public class BossHPBar : MonoBehaviour
{

    [SerializeField] Slider slider;

    Enemy enemy;



    public void SetTarget(Boss target)
    {
        enemy = target;

        slider.maxValue = enemy.maxHp;
        slider.value = enemy.currentHp;
    }



    void Start()
    {
        
    }

    
    void Update()
    {
        
        if(enemy==null)
        {
            Destroy(gameObject);
            return;
        }


        slider.value = enemy.currentHp;
    }
}
