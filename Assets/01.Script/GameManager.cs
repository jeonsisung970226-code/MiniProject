using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem.Switch;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    [SerializeField] int currentLife = 3;
    [SerializeField] int maxLife = 5;

    [SerializeField] int currentBomber = 0;
    [SerializeField] int maxBomber = 3;

    [SerializeField] int currentWeapon = 1;
    [SerializeField] int maxWeapon = 3;


    [SerializeField] GameObject player;
    [SerializeField] Transform spawnPoint;

    int score;

    bool isGame = true;

    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

        }
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void ResetItem() // 부활할때 먹었던 아이템 초기화 함수
    {
        currentBomber = 1;
        currentWeapon = 1;

        UIManager.Instance.ChangerBomber(currentBomber);
        UIManager.Instance.ChangerLife(currentLife);

    }

    public IEnumerator Resurrection() //부활 코루틴 함수
    {

        if (currentLife > 0)      // 플레이어 목숨이 남아 있다면 부활
        {
            currentLife--;

            

            ResetItem();

            yield return new WaitForSecondsRealtime(1.5f);

            Instantiate(player, spawnPoint.position, Quaternion.identity);
        }
        else
            GameOver();         // 플레이어 목숨이 없다면 게임오버 함수 호출

    }

    public void ReStartCoroutine()  // 부활 코루틴 시작 함수
    {
        StartCoroutine(Resurrection());
    }

    void GameStart()  // 게임시작시 플레이어 생성
    {
        score = 0;  // 시작 할 때 0점


        Instantiate(player, spawnPoint.position, Quaternion.identity);
        UIManager.Instance.ChangerBomber(currentBomber);
        UIManager.Instance.ChangerLife(currentLife);
    }

    public void GameOver()     // 게임오버 되면 게임을 정지하는 함수
    {
        Time.timeScale = 0;

    }


    public void AddLife()   // 목숨 먹었을 때 함수
    {
        if (currentLife >= maxLife)
        {
            Debug.Log("목숨이 최대치입니다");

            return;
        }

        currentLife++;
        Debug.Log($"목숨증가 현재목숨 :{currentLife}");
        UIManager.Instance.ChangerLife(currentLife);
    }


    public void AddBomber() // 레이져탄 먹었을 때 함수
    {
        if (currentBomber >= maxBomber)
        {
            Debug.Log("레이져탄창이 최대치입니다");

            return;
        }

        currentBomber++;
        Debug.Log($"레이져탄증가 현재 레이져탄 :{currentBomber}");
        UIManager.Instance.ChangerBomber(currentBomber);
    }


    public void UseBomber()    // 레이져 사용 함수
    {
        if (currentBomber <= 0)
        {
            Debug.Log("레이져탄이 없습니다");
            return;
        }

        Debug.Log("레이져을 사용했습니다");
        currentBomber--;
        Debug.Log($"현재 레이져탄 : {currentBomber}");
        UIManager.Instance.ChangerBomber(currentBomber);
    }

    public bool IsBomber()    // 레이져탄 사용가능 여부 파악 함수
    {
        if (currentBomber > 0)
            return true;
        else
            return false;
    }


    public void AddWeapon()               // 공격력 아이템 먹었을 때
    {
        currentWeapon++;
        currentWeapon = Mathf.Clamp(currentWeapon, 1, maxWeapon);

    }

    public int GetCurrentWeapon()
    {
        return currentWeapon;
    }

    public void DieMonster()    // 몬스터 사망을 게임매니져에서 관리해서 점수관리를 함
    {
        score += 10;

        UIManager.Instance.Score(score);
    }


    public void GamePuse()    // 게임 일시정지 기능
    {
        Time.timeScale = 0;
        isGame = false;
    }

    public void GameRestart()   // 게임 일시정지 풀기
    {
        if (isGame == false)
        {
            Time.timeScale = 1;
        }
        else return;
    }


    public void GameClear()
    {
        // 씬 이동

    }





    void Start()
    {
        GameStart();
    }


    void Update()
    {

    }
}
