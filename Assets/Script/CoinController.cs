//硬幣掉落刪除跟接住

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int value = 10;          // 金幣 1000 / 銀幣 100 / 銅幣 10（在 Prefab 的 Inspector 設定）
    public float speed = 3.0f;      
    public float destroyY = -7.0f;  // 低於這個 y 就刪除

    public float r1 = 0.5f;         // 硬幣半徑
    public float r2 = 1.0f;         // 角色半徑

    GameObject player;
    GameObject director;

    void Start()
    {
        this.player = GameObject.Find("Player");
        this.director = GameObject.Find("GameDirector");
    }

    void Update()
    {
        //從上往下掉
        transform.position += Vector3.down * speed * Time.deltaTime;

        //讓硬幣旋轉
        transform.Rotate(0, 180 * Time.deltaTime, 0, Space.World);

        //掉出畫面就刪除
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        //d < r1 + r2 代表碰到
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
