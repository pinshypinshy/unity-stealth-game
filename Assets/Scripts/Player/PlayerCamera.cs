using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private GameObject mainCamera;
    float mouseSensitivity = 800f; //WebGLでBuild時100f

    private float xRotation = 0f;
    private Vector3 defaultLocalPosition;
    private Vector3 zoomedOutLocalPosition;

    void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked; // マウスカーソルを画面中央に固定＆非表示

        // 初期のカメラ位置を記憶（ローカル座標）
        defaultLocalPosition = mainCamera.transform.localPosition;
        zoomedOutLocalPosition = defaultLocalPosition + new Vector3(0f, 0f, -1f); // Z方向に後退
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftAlt)) return;
        
        // マウスの移動量を取得
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // カメラの縦回転（ピッチ）を更新（上限・下限を設定）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -10f, 30f);

        // カメラ（自分自身）を上下に回転
        mainCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // プレイヤーの体を左右に回転
        cameraPivot.Rotate(Vector3.up * mouseX);
    }

    public void ZoomIn()
    {
        mainCamera.transform.localPosition = defaultLocalPosition;
    }

    public void ZoomOut()
    {
        mainCamera.transform.localPosition = zoomedOutLocalPosition;
    }
}
