using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 產生器（Factory）：每隔 Interval 秒，在隨機 x 位置產生金/銀/銅幣
public class CoinGenerator : MonoBehaviour
{
    // ---- Prefab 插座（outlet，簡報 8-7-7）----
    public GameObject goldPrefab;    // 金幣 1000
    public GameObject silverPrefab;  // 銀幣 100
    public GameObject copperPrefab;  // 銅幣 10

    // ---- 可調整參數 ----
    public float interval = 1.0f;    // Interval：每幾秒產生一個
    public float speed = 3.0f;       // Speed：掉落速度
    [Range(0, 100)] public int goldRate = 10;    // Rate：金幣出現機率 (%)
    [Range(0, 100)] public int silverRate = 30;  // Rate：銀幣出現機率 (%)，剩下的是銅幣

    public float minX = -8.0f;       // 隨機位置左邊界
    public float maxX = 8.0f;        // 隨機位置右邊界
    public float spawnY = 7.0f;      // 從畫面上方出現

    float delta = 0;                 // 「竹筒接水」計時器

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.interval)
        {
            this.delta = 0;

            // 依機率決定要產生哪一種硬幣
            GameObject prefab;
            int dice = Random.Range(0, 100);   // 0~99
            if (dice < goldRate)                    prefab = goldPrefab;
            else if (dice < goldRate + silverRate)  prefab = silverPrefab;
            else                                    prefab = copperPrefab;

            GameObject go = Instantiate(prefab);
            float px = Random.Range(minX, maxX);          // 由左至右隨機位置
            go.transform.position = new Vector3(px, spawnY, 0);
            go.GetComponent<CoinController>().speed = this.speed;
        }
    }
}
