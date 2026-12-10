//隨機產生硬幣(prefab)

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinGenerator : MonoBehaviour
{
    public GameObject goldPrefab;   
    public GameObject silverPrefab;
    public GameObject copperPrefab; 

    public float interval = 1.0f;    //每幾秒產生一個
    public float speed = 3.0f;       //掉落速度
    [Range(0, 100)] public int goldRate = 10;    
    [Range(0, 100)] public int silverRate = 30;

    public float minX = -8.0f;
    public float maxX = 8.0f;
    public float spawnY = 7.0f;

    float delta = 0;

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.interval)
        {
            this.delta = 0;

            // 依機率決定要產生哪一種硬幣
            GameObject prefab;
            int dice = Random.Range(0, 100);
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
