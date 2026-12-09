
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallChase : MonoBehaviour
{
    [Header("プレイヤー設定")]
    public Transform player;

    [Header("ボールの移動設定")]
    public float downSpeed = 3f;
    public float chaseSpeed = 5f;
    public float targetHeight = 1f;

    [Header("トリガー設定")]
    [Min(1)]
    public int activateCells = 2;

    [Min(1)]
    public int destroyCells = 4;

    [Min(0.1f)]
    public float cellScale = 5f;

    [Header("デバッグ表示")]
    public bool showGizmos = true;

    private Rigidbody rb;

    private bool activated;
    private bool chasing;
    private bool finished;
    private bool configured;

    private Vector3 moveDirection;
    private Vector3 chaseStart;

    private Vector3 activatePosition;
    private Vector3 destroyPosition;

    private float landingY;
    private float floorHeight;
    private float travelDistance;

    private Quaternion initialRotation;
    private float currentRotation;

    // =====================================
    // 初期化
    // =====================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;

        initialRotation = rb.rotation;

        landingY = targetHeight;
    }

    // =====================================
    // MazeGeneratorから設定を受け取る
    // =====================================

    public void Configure(
        Transform target,
        Vector3 direction,
        float floorY,
        float distance)
    {
        player = target;

        direction.y = 0f;
        moveDirection = direction.normalized;

        floorHeight = floorY;
        landingY = floorY + targetHeight;

        // 4マス先を消滅地点にする
        travelDistance = destroyCells * cellScale;

        // 通路の長さが不足している場合
        if (distance + 0.01f < travelDistance ||
            activateCells >= destroyCells ||
            moveDirection == Vector3.zero)
        {
            Debug.LogWarning(
                "ボールの通路または距離設定が不正です"
            );

            finished = true;
            Destroy(gameObject);
            return;
        }

        Vector3 origin = transform.position;
        origin.y = floorY;

        // 2マス先の起動位置
        activatePosition =
            origin +
            moveDirection *
            (activateCells * cellScale);

        // 4マス先の消滅位置
        destroyPosition =
            origin +
            moveDirection *
            travelDistance;

        configured = true;

        Debug.Log(
            "ボール起動位置：" + activatePosition
        );

        Debug.Log(
            "ボール消滅位置：" + destroyPosition
        );
    }

    // =====================================
    // プレイヤーの侵入判定
    // =====================================

    private void Update()
    {
        if (!configured ||
            activated ||
            finished ||
            player == null)
        {
            return;
        }

        Vector3 difference =
            player.position - activatePosition;

        // 起動範囲の高さ
        float playerY =
            player.position.y - floorHeight;

        bool insideHeight =
            playerY >= -0.5f &&
            playerY <= 3f;

        // 起動マスの範囲内にいるか
        bool insideCell =
            Mathf.Abs(difference.x) <
                cellScale * 0.5f &&
            Mathf.Abs(difference.z) <
                cellScale * 0.5f;

        if (insideCell && insideHeight)
        {
            Activate();
        }
    }

    // =====================================
    // ボールを起動
    // =====================================

    public void Activate()
    {
        if (activated || finished)
        {
            return;
        }

        activated = true;

        Debug.Log("ボールギミック起動！");
    }

    // =====================================
    // ボールの落下・移動
    // =====================================

    private void FixedUpdate()
    {
        if (!activated || finished)
        {
            return;
        }

        if (!chasing)
        {
            FallBall();
            return;
        }

        MoveBall();
    }

    // =====================================
    // 落下処理
    // =====================================

    private void FallBall()
    {
        Vector3 pos = rb.position;

        pos.y = Mathf.MoveTowards(
            pos.y,
            landingY,
            Mathf.Max(0.01f, downSpeed) *
            Time.fixedDeltaTime
        );

        rb.MovePosition(pos);

        currentRotation = Mathf.MoveTowards(
            currentRotation,
            180f,
            360f * Time.fixedDeltaTime
        );

        rb.MoveRotation(
            initialRotation *
            Quaternion.Euler(
                0f, 0f, currentRotation
            )
        );

        if (Mathf.Abs(pos.y - landingY) > 0.001f)
        {
            return;
        }

        rb.position = pos;

        // 手動配置時の互換処理
        if (!configured)
        {
            if (player == null)
            {
                finished = true;
                return;
            }

            moveDirection =
                player.position - pos;

            moveDirection.y = 0f;
            moveDirection.Normalize();
        }

        chaseStart = pos;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        chasing = true;
    }

    // =====================================
    // 直線移動
    // =====================================

    private void MoveBall()
    {
        float speed = Mathf.Max(0f, chaseSpeed);

        if (configured)
        {
            // 進行方向に何メートル進んだか
            float movedDistance = Vector3.Dot(
                rb.position - chaseStart,
                moveDirection
            );

            float remaining =
                travelDistance - movedDistance;

            // 4マス先に到達したら消滅
            if (remaining <= 0.02f)
            {
                DestroyBall();
                return;
            }

            // 消滅地点を通り過ぎないようにする
            speed = Mathf.Min(
                speed,
                remaining / Time.fixedDeltaTime
            );
        }

        Vector3 velocity = rb.linearVelocity;

        velocity.x = moveDirection.x * speed;
        velocity.z = moveDirection.z * speed;

        rb.linearVelocity = velocity;
    }

    // =====================================
    // 衝突判定
    // =====================================

    private void OnCollisionEnter(
        Collision collision)
    {
        if (!chasing || finished)
        {
            return;
        }

        // プレイヤーとの衝突
        if (player != null &&
            (collision.transform == player ||
             collision.transform.IsChildOf(player)))
        {
            StopBall();
            return;
        }

        // 正面の壁との衝突
        foreach (ContactPoint contact
                 in collision.contacts)
        {
            if (Vector3.Dot(
                contact.normal,
                moveDirection) < -0.5f)
            {
                StopBall();
                break;
            }
        }
    }

    // =====================================
    // ボール停止
    // =====================================

    private void StopBall()
    {
        finished = true;
        chasing = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    // =====================================
    // ボール消滅
    // =====================================

    private void DestroyBall()
    {
        finished = true;
        chasing = false;

        Debug.Log(
            "ボールが消滅地点に到達しました"
        );

        Destroy(gameObject);
    }

    // =====================================
    // Sceneビューで判定位置を表示
    // =====================================

    private void OnDrawGizmos()
    {
        if (!showGizmos || !configured)
        {
            return;
        }

        Vector3 size = new Vector3(
            cellScale,
            3.5f,
            cellScale
        );

        // 緑：起動範囲
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            activatePosition +
            Vector3.up * 1.25f,
            size
        );

        // 赤：消滅地点の目印
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            destroyPosition +
            Vector3.up * 1.25f,
            size
        );

        // 黄色：移動経路
        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            activatePosition,
            destroyPosition
        );
    }
}
