using UnityEngine;

public class BallThrower : MonoBehaviour
{
    [Header("投げ出す力")]
    public float throwForce = 15f;

    void Update()
    {
        // マウスの左クリック（または画面タップ）が押されたら
        if (Input.GetMouseButtonDown(0))
        {
            ThrowBall();
        }
    }

    void ThrowBall()
    {
        // 1. 空の球体（Sphere）を生成
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        // 2. 大きさを少し小さくする（0.3メートル）
        ball.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        // 3. カメラの少し前に配置
        ball.transform.position = transform.position + transform.forward * 0.8f;

        // 4. 重力と物理演算（Rigidbody）を追加
        Rigidbody rb = ball.AddComponent<Rigidbody>();

        // 5. カメラが向いている前方向へ勢いよく飛ばす
        rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);

        // 6. 5秒後に自動的に消去（重くならないように）
        Destroy(ball, 5f);
    }
}