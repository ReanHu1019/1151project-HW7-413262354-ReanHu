using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 掉落物控制：往下掉、掉出畫面自動 Destroy、被角色接住通知導演加分
public class CoinController : MonoBehaviour
{
    public int value = 10;          // 金幣 1000 / 銀幣 100 / 銅幣 10（在 Prefab 的 Inspector 設定）
    public float speed = 3.0f;      // 掉落速度（產生器會覆蓋這個值）
    public float destroyY = -7.0f;  // 低於這個 y 就刪除

    public float r1 = 0.5f;         // 硬幣的半徑
    public float r2 = 1.0f;         // 角色的半徑

    GameObject player;
    GameObject director;

    void Start()
    {
        // 和簡報 8-6、8-9 一樣，用名字找到角色和導演
        this.player = GameObject.Find("Player");
        this.director = GameObject.Find("GameDirector");
    }

    void Update()
    {
        // 1) 從上方往下掉（用世界座標往下，硬幣自己旋轉也不影響方向）
        transform.position += Vector3.down * speed * Time.deltaTime;

        // 小裝飾：讓硬幣旋轉
        transform.Rotate(0, 180 * Time.deltaTime, 0, Space.World);

        // 2) 掉出畫面就刪除
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        // 3) 碰撞偵測（簡報 8-6 的圓形判定：d < r1 + r2 代表碰到）
        if (this.player == null) return;
        Vector3 p1 = transform.position;              // 硬幣的圓心
        Vector3 p2 = this.player.transform.position;  // 角色的圓心
        float d = (p1 - p2).magnitude;

        if (d < r1 + r2)
        {
            // 被角色接住 → 通知導演加錢
            if (this.director != null)
            {
                this.director.GetComponent<GameDirector>().AddMoney(value);
            }
            Destroy(gameObject);
        }
    }
}
