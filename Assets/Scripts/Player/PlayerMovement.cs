using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraPivotTransform;
    public static float walkSpeed = 3f;         // 通常の歩く速度
    public static float runSpeed = 5f;          // Shiftを押しているときの速度
    public Transform cameraTransform;
    bool wasMoving;

    private Rigidbody rb;
    private Animator animator;
    string currentAnimation = "";
    Vector3 lastPos;
    public bool isWarping = false;
    public bool isOnTrap = false;
    AudioController audioController;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        SetAnimation();
        if (PlayerScript.isInBox) return;
        if (isWarping) return;

        SetSpeed();

        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D or ←/→
        float vertical = Input.GetAxisRaw("Vertical");     // W/S or ↑/↓

        // 入力ベクトル
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            // カメラの向きに基づいて方向を変換
            Vector3 camForward = cameraPivotTransform.forward;
            Vector3 camRight = cameraPivotTransform.right;

            // 水平方向だけ使う（Y軸の影響を除く）
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            // 入力をカメラ基準の方向に変換
            Vector3 moveDir = camForward * inputDirection.z + camRight * inputDirection.x;

            float currentSpeed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                ? runSpeed
                : walkSpeed;

            Vector3 velocity = moveDir * currentSpeed;

            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

            // プレイヤーの向きを移動方向に合わせる（オプション）
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            //rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, 1f * Time.fixedDeltaTime);
            rb.rotation = targetRotation;
        }
        wasMoving = GetMoveKey();
    }

    void SetSpeed()
    {
        if (PlayerScript.isInBox)
        {
            walkSpeed = 1f;
            runSpeed = 1f;
        }
        else
        {
            walkSpeed = 3f;
            runSpeed = 5f;
        }
    }

    void SetAnimation()
    {
        bool isMoving = GetMoveKey();
        bool isShiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (PlayerScript.isInBox) isMoving = false;

        string animationName;
        if (!isMoving) animationName = "Idle";
        else if (!isShiftHeld) animationName = "Walk_N";
        else animationName = "Run_N";

        if (animationName != currentAnimation)
        {
            animator.Play(animationName);
            currentAnimation = animationName;
        }
    }

    bool GetMoveKey()
    {
        KeyCode[] moveKeys = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.UpArrow, KeyCode.LeftArrow, KeyCode.DownArrow, KeyCode.RightArrow };
        foreach (var key in moveKeys)
        {
            if (Input.GetKey(key)) return true;
        }
        return false;
    }

    public void ReportFootsteps()
    {
        if (!isOnTrap)
        {
            audioController.PlayFootsteps();
        }
        else
        {
            audioController.PlayTrapSound();
        }
        
    }

    public void HideInBox(GameObject boxObj)
    {
        lastPos = this.transform.position;
        this.gameObject.GetComponent<PlayerCamera>().ZoomOut();
        this.transform.position = boxObj.transform.position;
    }

    public void LeaveBox()
    {
        this.gameObject.GetComponent<PlayerCamera>().ZoomIn();
        this.transform.position = lastPos;
    }
}
