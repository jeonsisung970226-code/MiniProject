using UnityEngine;
using TMPro;
public class UIManager : MonoBehaviour
{
    
    [SerializeField] GameObject[] lifeIcons;          // 목숨 나타낼 UI      , 최대목숨이 5개라서 배열로 5개 인스펙터에서 설정함
    [SerializeField] GameObject[] bomberIcons;        // 레이져탄 나타낼 UI  , 최대탄이 3개라서 배열로 3개 인스펙터에서 설정함

    [SerializeField] TextMeshProUGUI scoreText;    // 점수표시 UI

    public static UIManager Instance;

    [SerializeField] GameObject bossHpBar;
    [SerializeField] Transform canvas;


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }


    void Start()
    {
        
    }

    public void ChangerLife(int currentLife)                    // 목숨 변화 UI 함수
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            lifeIcons[i].SetActive(i < currentLife);
        }
    }

    public void ChangerBomber(int currentBomber)          // 레이져탄 변화 UI 함수
    {
        for (int i = 0; i < bomberIcons.Length; i++)
        {
            bomberIcons[i].SetActive(i < currentBomber);
        }
    }
   

    public void Score(int score)   // 점수표시 함수
    {
        scoreText.text = $"{score}";
    }


    public void CreateBossHpBar(Boss boss)
    {
        GameObject obj = Instantiate(bossHpBar, canvas);

        BossHPBar hpBar = obj.GetComponent<BossHPBar>();

        hpBar.SetTarget(boss);
    }
}
