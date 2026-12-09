using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 角色控制：用鍵盤 ← → (或 A / D) 左右移動
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8.0f;   // 每秒移動距離
    public float limitX = 8.0f;      // 角色可以移動的左右邊界

    void Update()
    {
        float dx = 0;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))  dx = -1;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dx = 1;

        // 乘上 Time.deltaTime：不同電腦影格數不同也能等速移動
        transform.position += new Vector3(dx * moveSpeed * Time.deltaTime, 0, 0);

        // 不讓角色跑出畫面
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -limitX, limitX);
        transform.position = p;
    }
}
