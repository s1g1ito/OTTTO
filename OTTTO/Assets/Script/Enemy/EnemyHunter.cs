using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyHunter : MonoBehaviour
{
    [Header("œpœjİ’è")]
    public Transform[] patrolPoints;
    public float arriveDistance = 0.5f;

    [Header("ˆÚ“®İ’è")]
    public float moveSpeed = 3f;

    [Header("Player”­Œ©İ’è")]
    [Tooltip("EnemyHunter‚ğ’†S‚Æ‚µ‚½360‹‚Ì”­Œ©‹——£")]
    public float viewDistance = 10f;

    [Tooltip("Player‚ğŒŸ’m‚·‚é‚‚³")]
    public float rayHeight = 1f;

    [Header("‹ŠE‚ğÕ‚éƒŒƒCƒ„[")]
    [Tooltip("Wall‚È‚ÇA‹ŠE‚ğÕ‚éLayer‚¾‚¯‚ğİ’è‚µ‚Ä‚­‚¾‚³‚¢BGround‚Í“ü‚ê‚Ü‚¹‚ñB")]
    public LayerMask visionObstacleMask;

    private NavMeshAgent agent;
    private Transform player;

    private int currentPoint = 0;

    // ˆê“xPlayer‚ğ”­Œ©‚µ‚½‚çtrue
    // ˆÈ~‚Í‰i‰“‚É’ÇÕ‚·‚é
    private bool isChasing = false;


    // ==================================================
    // Start
    // ==================================================

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = moveSpeed;
        agent.stoppingDistance = arriveDistance;


        // ==========================================
        // Playeræ“¾
        // ==========================================

        GameObject obj =
            GameObject.FindGameObjectWithTag("Player");

        if (obj != null)
        {
            player = obj.transform;

            Debug.Log(
                "yEnemyHunterzPlayer‚ğæ“¾‚µ‚Ü‚µ‚½"
            );
        }
        else
        {
            Debug.LogError(
                "yEnemyHunterzPlayerƒ^ƒO‚ÌƒIƒuƒWƒFƒNƒg‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );
        }


        // ==========================================
        // NavMeshŠm”F
        // ==========================================

        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                "yEnemyHunterzNavMeshã‚É‚¢‚Ü‚¹‚ñI"
            );

            return;
        }


        // ==========================================
        // Å‰‚Íœpœj
        // ==========================================

        isChasing = false;

        if (patrolPoints != null &&
            patrolPoints.Length > 0)
        {
            if (patrolPoints[0] != null)
            {
                agent.isStopped = false;

                agent.SetDestination(
                    patrolPoints[0].position
                );
            }
        }
    }


    // ==================================================
    // Update
    // ==================================================

    void Update()
    {
        // ==========================================
        // Player‚ªæ“¾‚Å‚«‚Ä‚¢‚È‚¢
        // ==========================================

        if (player == null)
        {
            Patrol();

            return;
        }


        // ==========================================
        // Agent‚ª–³Œø
        // ==========================================

        if (agent == null ||
            !agent.enabled)
        {
            return;
        }


        // ==========================================
        // NavMeshã‚É‚¢‚È‚¢
        // ==========================================

        if (!agent.isOnNavMesh)
        {
            return;
        }


        // ==========================================
        // ’ÇÕ’†
        // ==========================================

        if (isChasing)
        {
            // Player‚Ì•ûŒü‚ğŒü‚­
            Vector3 lookDirection =
                player.position -
                transform.position;

            lookDirection.y = 0f;

            if (lookDirection != Vector3.zero)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(
                        lookDirection
                    );

                transform.rotation =
                    Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        5f * Time.deltaTime
                    );
            }


            // Player‚ğ‰i‹v’ÇÕ
            agent.isStopped = false;

            agent.SetDestination(
                player.position
            );

            return;
        }


        // ==========================================
        // ’ÇÕ‚µ‚Ä‚¢‚È‚¢
        // ==========================================

        if (CanSeePlayer())
        {
            Debug.Log(
                "================================"
            );

            Debug.Log(
                "yEnemyHunterz©•ª‚ÅPlayer‚ğ”­Œ©‚µ‚Ü‚µ‚½I"
            );

            Debug.Log(
                "yEnemyHunterz©—Í‚Å’ÇÕ‚ğŠJn‚µ‚Ü‚·"
            );

            Debug.Log(
                "================================"
            );

            StartChase();

            return;
        }


        // ==========================================
        // Player‚ğ”­Œ©‚µ‚Ä‚¢‚È‚¢
        // ¨ œpœj
        // ==========================================

        Patrol();
    }


    // ==================================================
    // œpœj
    // ==================================================

    void Patrol()
    {
        if (agent == null ||
            !agent.enabled ||
            !agent.isOnNavMesh)
        {
            return;
        }


        if (patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            return;
        }


        if (patrolPoints[currentPoint] == null)
        {
            return;
        }


        if (!agent.pathPending &&
            agent.remainingDistance <= arriveDistance)
        {
            currentPoint =
                (currentPoint + 1) %
                patrolPoints.Length;


            if (patrolPoints[currentPoint] != null)
            {
                agent.isStopped = false;

                agent.SetDestination(
                    patrolPoints[currentPoint].position
                );
            }
        }
    }

    // ==================================================
    // Player‚ª”­Œ©”ÍˆÍ‚É“ü‚Á‚Ä‚¢‚é‚©
    // 360‹E‰~Œ`”»’è
    // ‚½‚¾‚µWallƒ^ƒO‚ªŠÔ‚É‚ ‚ê‚Î”­Œ©‚µ‚È‚¢
    // ==================================================
    bool CanSeePlayer()
    {
        if (player == null)
        {
            return false;
        }

        // ==========================================
        // Hunter‚ÆPlayer‚Ì‹——£‚ğ‘ª‚é
        // ==========================================

        Vector3 hunterPosition = transform.position;
        Vector3 playerPosition = player.position;

        // ‚‚³‚Í–³‹‚µ‚Ä…•½‹——£‚¾‚¯‚Å”»’è
        hunterPosition.y = 0f;
        playerPosition.y = 0f;

        float distance =
            Vector3.Distance(
                hunterPosition,
                playerPosition
            );

        Debug.Log(
            "yEnemyHunterz‹——£F" +
            distance.ToString("F2") +
            "m / View DistanceF" +
            viewDistance.ToString("F2") +
            "m"
        );

        // ==========================================
        // View DistanceŠO‚È‚ç”­Œ©‚µ‚È‚¢
        // ==========================================

        if (distance > viewDistance)
        {
            return false;
        }

        Debug.Log(
            "yEnemyHunterz”­Œ©”ÍˆÍ“à‚Å‚·I"
        );

        // ==========================================
        // Hunter ¨ Player‚Ö‚ÌRay‚ğ”ò‚Î‚·
        // ==========================================

        Vector3 origin =
            transform.position +
            Vector3.up * rayHeight;

        Vector3 target =
            player.position +
            Vector3.up * rayHeight;

        Vector3 direction =
            target - origin;

        float rayDistance =
            direction.magnitude;

        if (rayDistance <= 0f)
        {
            return false;
        }

        RaycastHit[] hits =
            Physics.RaycastAll(
                origin,
                direction.normalized,
                rayDistance
            );

        // ‹ß‚¢Collider‚©‚ç‡”Ô‚ÉŠm”F
        System.Array.Sort(
            hits,
            (a, b) =>
                a.distance.CompareTo(b.distance)
        );

        // ==========================================
        // Ray‚É“–‚½‚Á‚½‚à‚Ì‚ğŠm”F
        // ==========================================

        foreach (RaycastHit hit in hits)
        {
            GameObject hitObject =
                hit.collider.gameObject;

            Debug.Log(
                "yEnemyHunterzRay‚ª“–‚½‚Á‚½F" +
                hitObject.name +
                " / TagF" +
                hitObject.tag
            );

            // ------------------------------------------
            // Wall‚È‚ç”­Œ©¸”s
            // ------------------------------------------

            if (IsWallObject(hitObject))
            {
                Debug.Log(
                    "yEnemyHunterzWall‰z‚µ‚È‚Ì‚ÅPlayer‚ğ”­Œ©‚Å‚«‚Ü‚¹‚ñ"
                );

                return false;
            }
        }

        // ==========================================
        // Wall‚ª‚È‚©‚Á‚½‚Ì‚Å”­Œ©
        // ==========================================

        Debug.Log(
            "yEnemyHunterzPlayer‚ğ”­Œ©‚µ‚Ü‚µ‚½I"
        );

        return true;
    }


    // ==================================================
    // Wall”»’è
    // ©•ª©g‚Ü‚½‚Íe‚ÉWallƒ^ƒO‚ª‚ ‚ê‚ÎWall
    // ==================================================

    bool IsWallObject(GameObject obj)
    {
        Debug.Log(
            "yEnemyHunterzWall”»’èŠJnF" +
            obj.name +
            " / TagF" +
            obj.tag
        );

        // ©•ª©g
        if (obj.CompareTag("Wall"))
        {
            Debug.Log(
                "yEnemyHunterz‚±‚ÌCollider©g‚ªWall‚Å‚·"
            );

            return true;
        }

        // e‚ğŠm”F
        Transform parent = obj.transform.parent;

        while (parent != null)
        {
            Debug.Log(
                "yEnemyHunterze‚ğŠm”FF" +
                parent.name +
                " / TagF" +
                parent.tag
            );

            if (parent.CompareTag("Wall"))
            {
                Debug.Log(
                    "yEnemyHunterze‚ÉWallƒ^ƒO‚ğ”­Œ©‚µ‚Ü‚µ‚½I"
                );

                return true;
            }

            parent = parent.parent;
        }

        Debug.Log(
            "yEnemyHunterzWallƒ^ƒO‚ÍŒ©‚Â‚©‚è‚Ü‚¹‚ñ‚Å‚µ‚½"
        );

        return false;
    }


    // ==================================================
    // ’ÇÕŠJn
    //
    // EnemyScout / CodeWatchTrigger‚È‚Ç‚©‚ç
    // ŒÄ‚Ño‚·‚±‚Æ‚ª‚Å‚«‚é
    // ==================================================

    public void StartChase()
    {
        Debug.Log(
            "================================"
        );

        Debug.Log(
            "yEnemyHunterz’ÇÕ’Ê’m‚ğóM‚µ‚Ü‚µ‚½I"
        );


        // ==========================================
        // ‚·‚Å‚É’ÇÕ’†
        // ==========================================

        if (isChasing)
        {
            Debug.Log(
                "yEnemyHunterz‚·‚Å‚É’ÇÕ’†‚Å‚·"
            );

            Debug.Log(
                "================================"
            );

            return;
        }


        // ==========================================
        // NavMeshAgentŠm”F
        // ==========================================

        if (agent == null)
        {
            Debug.LogError(
                "yEnemyHunterzNavMeshAgent‚ª‚ ‚è‚Ü‚¹‚ñI"
            );

            return;
        }


        if (!agent.enabled)
        {
            Debug.LogError(
                "yEnemyHunterzNavMeshAgent‚ª–³Œø‚Å‚·I"
            );

            return;
        }


        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                "yEnemyHunterzNavMeshã‚É‚¢‚Ü‚¹‚ñI"
            );

            return;
        }


        // ==========================================
        // PlayerŠm”F
        // ==========================================

        if (player == null)
        {
            Debug.LogError(
                "yEnemyHunterzPlayer‚ªæ“¾‚Å‚«‚Ä‚¢‚Ü‚¹‚ñI"
            );

            return;
        }


        // ==========================================
        // ’ÇÕŠJn
        // ==========================================

        isChasing = true;


        // ==========================================
        // Player‚Ì•ûŒü‚ğŒü‚­
        // ==========================================

        Vector3 lookDirection =
            player.position -
            transform.position;

        lookDirection.y = 0f;

        if (lookDirection != Vector3.zero)
        {
            transform.rotation =
                Quaternion.LookRotation(
                    lookDirection
                );
        }


        // ==========================================
        // Player‚ÖˆÚ“®
        // ==========================================

        agent.isStopped = false;

        agent.SetDestination(
            player.position
        );


        // ==========================================
        // ƒƒO
        // ==========================================

        Debug.Log(
            "yEnemyHunterz’ÇÕŠJn‚µ‚Ü‚µ‚½I"
        );

        Debug.Log(
            "yEnemyHunterz’ÇÕ‘ÎÛ = " +
            player.name
        );

        Debug.Log(
            "yEnemyHunterzPlayerˆÊ’u = " +
            player.position
        );

        Debug.Log(
            "yEnemyHunterz”­Œ©‹——£ = " +
            viewDistance
        );

        Debug.Log(
            "yEnemyHunterz‰i‹v’ÇÕƒ‚[ƒhŠJn"
        );

        Debug.Log(
            "================================"
        );
    }
}