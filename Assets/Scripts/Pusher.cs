using UnityEngine;

public class Pusher : MonoBehaviour
{
    Vector3 startPosition;

    public float amplitube; // 移動量プロパティ
    public float speed; // 移動速度プロパティ

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // 変位を計算 移動量の計算
        float z = amplitube * Mathf.Sin(Time.time * speed);

        // zを変位させたポジションに再設定 ポジションの反映
        transform.localPosition = startPosition + new Vector3(0, 0, z);
    }
}
