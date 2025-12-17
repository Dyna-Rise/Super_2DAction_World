using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 移動速度
    public float walkSpeed = 5f;
    public float runSpeed = 8f; // ダッシュ時の速度
    public float jumpForce = 10f;
    public float dashBrakeForce = 20f; // ダッシュ中のブレーキ力

    // 地面判定用
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    private bool isGrounded; //地面判定フラグ
    private bool isRunning; //ダッシュフラグ
    private float moveInput; //入力値 

    // 現在の横方向の速度
    private float currentHorizontalVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 地面判定
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius, 
            groundLayer);

        // 左右入力
        moveInput = Input.GetAxisRaw("Horizontal");

        // ダッシュ判定
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift); // Shiftキーでダッシュ

        // ジャンプ
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // ダッシュ中に逆方向キーを押したらブレーキ
        if (isRunning && !isGrounded) // 空中にいる間もダッシュジャンプでブレーキできるように
        {
            if (moveInput > 0 && rb.linearVelocity.x < 0) // 右入力で左に移動中の場合
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x + dashBrakeForce * Time.deltaTime, rb.linearVelocity.y);
                if (rb.linearVelocity.x > 0) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // 0を超えたら停止
            }
            else if (moveInput < 0 && rb.linearVelocity.x > 0) // 左入力で右に移動中の場合
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x - dashBrakeForce * Time.deltaTime, rb.linearVelocity.y);
                if (rb.linearVelocity.x < 0) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // 0を下回ったら停止
            }
        }
    }

    void FixedUpdate()
    {
        float targetSpeed = isRunning ? runSpeed : walkSpeed;

        // 地面にいる時のみ左右移動を制御
        if (isGrounded)
        {
            // 進行方向キーと逆方向キーが押された場合のブレーキ処理 (地面にいる時)
            if (moveInput == 0)
            {
                // 何も入力がない場合は徐々に減速
                rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.8f, rb.linearVelocity.y); // 摩擦のような減速
            }
            else if ((moveInput > 0 && rb.linearVelocity.x < 0) || (moveInput < 0 && rb.linearVelocity.x > 0))
            {
                // 逆方向キーが押された場合は急ブレーキ
                rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, rb.linearVelocity.y); // 即座に減速
            }
            else
            {
                // 通常移動
                rb.linearVelocity = new Vector2(moveInput * targetSpeed, rb.linearVelocity.y);
            }
        }
        else // 空中にいる時
        {
            // 空中での左右移動は地面にいる時よりも緩やかにする（マリオワールドのような操作感）
            // 加速はするが、すぐに最高速には達しない
            rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, moveInput * targetSpeed, 0.1f), rb.linearVelocity.y);
        }

        // ダッシュ中に逆方向キーを押したらブレーキ（地面にいる時用）
        // FixedUpdateで物理演算を行うため、ここで再度チェック
        if (isRunning && isGrounded)
        {
            if (moveInput > 0 && rb.linearVelocity.x < 0) // 右入力で左に移動中の場合
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x + dashBrakeForce * Time.fixedDeltaTime, rb.linearVelocity.y);
                if (rb.linearVelocity.x > 0) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
            else if (moveInput < 0 && rb.linearVelocity.x > 0) // 左入力で右に移動中の場合
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x - dashBrakeForce * Time.fixedDeltaTime, rb.linearVelocity.y);
                if (rb.linearVelocity.x < 0) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
    }

    void OnDrawGizmos()
    {
        // 地面判定のGizmo表示
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}