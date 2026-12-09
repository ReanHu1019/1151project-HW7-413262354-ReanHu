using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;   // 使用 TextMeshPro 文字要加這一行

// 導演：管理金錢與倒數時間、更新 UI、時間到停止遊戲
public class GameDirector : MonoBehaviour
{
    public TextMeshProUGUI moneyText;   // 顯示 Money 的文字（outlet）
    public TextMeshProUGUI timerText;   // 顯示 Timer 的文字（outlet）
    public GameObject generator;        // 產生器物件，時間到要停掉

    public float timeLimit = 60.0f;     // 倒數秒數

    int money = 0;
    float time;
    bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1;   // 確保重新開始時遊戲是在跑的
        this.time = this.timeLimit;
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        this.time -= Time.deltaTime;
        if (this.time <= 0)
        {
            this.time = 0;
            UpdateUI();
            GameOver();
            return;
        }
        UpdateUI();
    }

    // 角色接到硬幣時，由 CoinController 呼叫
    public void AddMoney(int value)
    {
        if (isGameOver) return;
        this.money += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        moneyText.text = "Money: $" + this.money.ToString();
        timerText.text = "Time: " + Mathf.CeilToInt(this.time).ToString();
    }

    void GameOver()
    {
        isGameOver = true;
        if (generator != null) generator.SetActive(false);  // 停止產生硬幣
        timerText.text = "Time Up!";
        Time.timeScale = 0;   // 所有用 Time.deltaTime 的移動都會停下來
        Debug.Log("Game Over! Money = " + this.money);
    }
}
