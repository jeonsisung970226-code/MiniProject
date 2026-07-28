using UnityEngine;
using System.Collections.Generic;

public class ItemDrop : MonoBehaviour
{
    public static ItemDrop Instance;
    [SerializeField] GameObject target;
 
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

        }
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }



    [SerializeField] List<GameObject> items;   // 아이템의 종류들을 넣어 둘 리스트

    public void DropItem(Vector3 pos)             // 아이템을 랜덤으로 생성하는 함수
    {
        if (items.Count == 0)           // 아이템 리스트에 없을 때 에러나는 것을 방지
            return;

        int randomIndex = Random.Range(0, items.Count);
        Instantiate(items[randomIndex], pos, Quaternion.identity);  
    }




    void Start()
    {

    }


    void Update()
    {

    }
}
