using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3.0f; // 敵の移動スピード
    public Transform target;       // 向かう先（客やプレイヤーなど）

    void Update()
    {
        // ターゲットが設定されていれば、その方向を向いて前進する
        if (target != null)
        {
            Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, target.position.z);
            transform.LookAt(targetPosition);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }

    // 何かとぶつかったときの処理
    private void OnCollisionEnter(Collision collision)
    {
        // ぶつかった相手のタグが「Ball」だったら自分（敵）を消す
        if (collision.gameObject.CompareTag("Ball"))
        {
            Destroy(gameObject);
        }
    }
}