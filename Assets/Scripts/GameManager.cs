using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    private float spawningTime = 5f;
    private float spawnTimerTime = 0f;
    private float gameTimerTime = 0f;

    public GameObject[] ZombiePrefabs;
    public GameObject ResultUI;

    public Transform[] SpawnPositions;

    public Tank tank;

    public TextMeshProUGUI timerText;
    public TextMeshProUGUI victoryText;

    public bool isGameOver = false;

    // Update is called once per frame
    void Update()
    {
        // 타이머 시간 올림
        spawnTimerTime += Time.deltaTime;
        gameTimerTime += Time.deltaTime;

        timerText.text = (60f - gameTimerTime).ToString("0");

        if (tank.HP <= 0)
        {
            GameOver(false);
        }

        if (gameTimerTime >= 60f)
        {
            GameOver(true);
        }

        // 5초가 지나면
        if (spawnTimerTime >= spawningTime)
        {
            SpawnZombie();
            spawnTimerTime = 0;
            // 점점 더 빠르게 나오게 함
            spawningTime = spawningTime * 0.95f;
        }
    }

    private void GameOver(bool isWin)
    {
        // 이미 기본값이 Victory이기 때문에 졌을 때만 구성하려고 함
        if (isWin == false) victoryText.text = "Lose..";
        ResultUI.SetActive(true);
        Time.timeScale = 0f;
        isGameOver = true;
    }

    private void SpawnZombie()
    {
        Vector3 spawnPosition = SpawnPositions[Random.Range(0, SpawnPositions.Length)].position;
        Instantiate(ZombiePrefabs[Random.Range(0, 2)], spawnPosition, Quaternion.identity);
    }
}