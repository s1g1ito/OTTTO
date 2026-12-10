
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class spaiderchase : MonoBehaviour
{
    [Header("プレイヤー設定")]
    public Transform player;

    [Header("移動設定")]
    public float downSpeed = 3f;
    public float chaseSpeed = 5f;
    public float targetHeight = 1f;
    public float rotationSpeed = 360f;

    [Header("消滅設定")]
    public float chaseTime = 15f;

    [Header("起動範囲")]
    public float triggerSize = 5f;
    public float triggerHeight = 4f;

    [Header("モデルの向き")]
    public float rotationOffset = 180f;

    [Header("デバッグ表示")]
    public bool showGizmos = true;

    private Rigidbody rb;
    private NavMeshAgent agent;

    private bool activated;
    private bool chasing;
    private bool configured;

    private float landingY;
    private float elapsedTime;
    private float currentRotation;

    private Quaternion startRotation;
    private Vector3 triggerPosition;

    private spaiderchase[] group;

    // =====================================
    // 初期化
    // =====================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();

        agent.enabled = false;

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints =
            RigidbodyConstraints.FreezeRotation;

        startRotation = transform.rotation;
        landingY = targetHeight;
    }

    // =====================================
    // MazeGeneratorから設定を受け取る
    // =====================================

    public void Configure(
        Transform target,
        Vector3 triggerCenter,
        float floorY,
        float cellSize,
        spaiderchase[] members)
    {
        player = target;

        triggerPosition = triggerCenter;
        triggerSize = cellSize;

        landingY = floorY + targetHeight;

        group = members;

        configured = true;
    }

    // =====================================
    // 起動・落下・追跡
    // =====================================

    private void Update()
    {
        if (!activated)
        {
            CheckTrigger();
            return;
        }

        if (!chasing)
        {
            FallSpider();
            return;
        }

        ChasePlayer();
    }

    // =====================================
    // プレイヤーの侵入判定
    // =====================================

    private void CheckTrigger()
    {
        if (!configured || player == null)
            return;

        Vector3 difference =
            player.position - triggerPosition;

        bool inside =
            Mathf.Abs(difference.x) <=
                triggerSize * 0.5f &&
            Mathf.Abs(difference.z) <=
                triggerSize * 0.5f &&
            Mathf.Abs(difference.y) <=
                triggerHeight * 0.5f;

        if (inside)
        {
            Activate();
        }
    }

    // =====================================
    // 複数のクモを同時起動
    // =====================================

    public void Activate()
    {
        if (activated) return;

        activated = true;

        if (group != null)
        {
            foreach (spaiderchase spider in group)
            {
                if (spider != null)
                {
                    spider.activated = true;
                }
            }
        }

        Debug.Log("クモギミック起動！");
    }

    // =====================================
    // 落下・180度回転
    // =====================================

    private void FallSpider()
    {
        Vector3 targetPosition = new Vector3(
            transform.position.x,
            landingY,
            transform.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            downSpeed * Time.deltaTime
        );

        currentRotation = Mathf.MoveTowards(
            currentRotation,
            180f,
            rotationSpeed * Time.deltaTime
        );

        transform.rotation =
            startRotation *
            Quaternion.Euler(
                0f, 0f, currentRotation
            );

        if (Vector3.Distance(
            transform.position,
            targetPosition) <= 0.05f)
        {
            StartChase();
        }
    }

    // =====================================
    // NavMeshによる追跡開始
    // =====================================

    private void StartChase()
    {
        Vector3 floorPosition = new Vector3(
            transform.position.x,
            landingY - targetHeight,
            transform.position.z
        );

        if (!NavMesh.SamplePosition(
            floorPosition,
            out NavMeshHit hit,
            1f,
            NavMesh.AllAreas))
        {
            Debug.LogWarning(
                name + "：NavMeshが見つかりません"
            );

            Destroy(gameObject);
            return;
        }

        transform.position =
            hit.position +
            Vector3.up * targetHeight;

        transform.rotation =
            startRotation *
            Quaternion.Euler(0f, 0f, 180f);

        agent.baseOffset = targetHeight;
        agent.speed = chaseSpeed;
        agent.acceleration = 20f;
        agent.angularSpeed = 720f;
        agent.stoppingDistance = 0.5f;

        // モデルの向きを独自に制御する
        agent.updateRotation = false;

        agent.enabled = true;

        if (!agent.Warp(hit.position))
        {
            Debug.LogWarning(
                name + "：NavMeshへの配置失敗"
            );

            Destroy(gameObject);
            return;
        }

        chasing = true;
        elapsedTime = 0f;
    }

    // =====================================
    // プレイヤー追跡
    // =====================================

    private void ChasePlayer()
    {
        elapsedTime += Time.deltaTime;

        // 一定時間経過したら消滅
        if (elapsedTime >= chaseTime)
        {
            DestroySpider();
            return;
        }

        if (player == null ||
            !agent.enabled ||
            !agent.isOnNavMesh)
        {
            return;
        }

        // プレイヤーの近くのNavMeshを取得
        if (NavMesh.SamplePosition(
            player.position,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }

        // 移動方向に顔を向ける
        Vector3 direction = agent.desiredVelocity;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction) *
                Quaternion.Euler(
                    0f, rotationOffset, 0f
                );

            transform.rotation =
                Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
        }
    }

    // =====================================
    // クモ消滅
    // =====================================

    private void DestroySpider()
    {
        Debug.Log(name + "：追跡時間終了");

        Destroy(gameObject);
    }

    // =====================================
    // 起動範囲の可視化
    // =====================================

    private void OnDrawGizmos()
    {
        if (!showGizmos || !configured)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            triggerPosition,
            new Vector3(
                triggerSize,
                triggerHeight,
                triggerSize
            )
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            transform.position,
            triggerPosition
        );
    }
}
