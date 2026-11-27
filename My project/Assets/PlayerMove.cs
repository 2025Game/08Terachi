using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5.0f; // 移動スピード
    public float mouseSensitivity = 2.0f; // マウス感度

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // プレイ中にマウスカーソルを画面中央に固定して非表示にする
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. 視点移動（マウス操作） ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f); // 上下の首振りを制限

        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);

        // --- 2. プレイヤー移動（WASDキー操作） ---
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        move.y = 0; // 上下移動の固定

        transform.position += move.normalized * moveSpeed * Time.deltaTime;
    }
}