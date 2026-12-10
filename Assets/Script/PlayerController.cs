//角色移動

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8.0f;
    public float limitX = 8.0f;

    void Update()
    {
        float dx = 0;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))  dx = -1;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dx = 1;

        transform.position += new Vector3(dx * moveSpeed * Time.deltaTime, 0, 0);

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -limitX, limitX);
        transform.position = p;
    }
}
