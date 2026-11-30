
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class MinimapRoute : MonoBehaviour
{
    [Header("基本設定")]
    public Transform player;
    public Transform goal;
    public LineRenderer routeLine;

    [Header("rootのNavMesh Surface")]
    [SerializeField]
    private NavMeshSurface targetSurface;

    [Tooltip("PlayerやGoalの近くのNavMeshを探す距離")]
    [Min(0.1f)]
    public float navMeshSearchDistance = 2f;

    [Header("Route Settings")]
    public float displayTime = 5f;
    public float heightOffset = 0.15f;
    public float lineWidth = 0.04f;

    [Header("Wall Settings")]
    public LayerMask wallLayer;
    public float rayDistance = 5f;
    public float wallCheckHeight = 0.5f;

    [Header("Path Settings")]
    [Min(1)]
    public int pointsPerSegment = 10;

    [Header("Corner Settings")]
    public float maxCornerOffset = 1.0f;

    private NavMeshPath path;
    private Coroutine hideCoroutine;

    // 最後に確認したNavMeshデータ
    private NavMeshData previousNavMeshData;

    // ==========================
    // 初期設定
    // ==========================

    private void Awake()
    {
        path = new NavMeshPath();
    }

    private void Start()
    {
        FindRootNavMeshSurface();

        if (targetSurface != null)
        {
            previousNavMeshData =
                targetSurface.navMeshData;
        }

        if (routeLine == null)
        {
            Debug.LogError(
                "【MinimapRoute】Route Lineが未設定です"
            );
            return;
        }

        routeLine.enabled = false;
        routeLine.useWorldSpace = true;

        routeLine.startWidth = lineWidth;
        routeLine.endWidth = lineWidth;

        routeLine.numCornerVertices = 4;
        routeLine.numCapVertices = 4;

        routeLine.positionCount = 0;
    }

    // ==========================
    // rootのNavMesh Surface取得
    // ==========================

    private void FindRootNavMeshSurface()
    {
        if (targetSurface != null)
        {
            return;
        }

        GameObject rootObject =
            GameObject.Find("root");

        if (rootObject != null)
        {
            targetSurface =
                rootObject.GetComponent<NavMeshSurface>();
        }

        if (targetSurface == null)
        {
            Debug.LogWarning(
                "【MinimapRoute】rootのNavMesh Surfaceが" +
                "見つかりません。Inspectorで設定してください。"
            );
        }
    }

    // ==========================
    // 迷路再生成の確認
    // ==========================

    private void Update()
    {
        if (targetSurface == null)
        {
            return;
        }

        NavMeshData currentNavMeshData =
            targetSurface.navMeshData;

        // NavMeshデータが変わった場合
        if (currentNavMeshData != previousNavMeshData)
        {
            previousNavMeshData = currentNavMeshData;

            // 古い迷路のルートを消す
            HideRouteImmediately();

            Debug.Log(
                "【MinimapRoute】NavMeshの変更を検知しました。" +
                "古いルートを非表示にしました。"
            );
        }
    }

    // ==========================
    // ゴールまでのルート表示
    // ==========================

    public void ShowRoute()
    {
        // 参照確認
        if (player == null ||
            goal == null ||
            routeLine == null)
        {
            Debug.LogError(
                "【MinimapRoute】Player、Goal、" +
                "Route Lineを設定してください。"
            );

            HideRouteImmediately();
            return;
        }

        if (targetSurface == null)
        {
            FindRootNavMeshSurface();
        }

        if (targetSurface == null ||
            !targetSurface.isActiveAndEnabled ||
            targetSurface.navMeshData == null)
        {
            Debug.LogWarning(
                "【MinimapRoute】rootのNavMeshが" +
                "使用できません。"
            );

            HideRouteImmediately();
            return;
        }

        // ==========================
        // rootと同じAgent Typeを使用
        // ==========================

        NavMeshQueryFilter filter =
            new NavMeshQueryFilter
            {
                agentTypeID = targetSurface.agentTypeID,
                areaMask = NavMesh.AllAreas
            };

        // ==========================
        // PlayerのNavMesh座標を取得
        // ==========================

        NavMeshHit playerHit;

        bool playerFound = NavMesh.SamplePosition(
            player.position,
            out playerHit,
            navMeshSearchDistance,
            filter
        );

        if (!playerFound)
        {
            Debug.LogWarning(
                "【MinimapRoute】Playerの近くに" +
                "NavMeshがありません。"
            );

            HideRouteImmediately();
            return;
        }

        // ==========================
        // GoalのNavMesh座標を取得
        // ==========================

        NavMeshHit goalHit;

        bool goalFound = NavMesh.SamplePosition(
            goal.position,
            out goalHit,
            navMeshSearchDistance,
            filter
        );

        if (!goalFound)
        {
            Debug.LogWarning(
                "【MinimapRoute】Goalの近くに" +
                "NavMeshがありません。" +
                "Goalの位置を確認してください。"
            );

            HideRouteImmediately();
            return;
        }

        // ==========================
        // NavMeshで経路計算
        // ==========================

        if (path == null)
        {
            path = new NavMeshPath();
        }

        bool found = NavMesh.CalculatePath(
            playerHit.position,
            goalHit.position,
            filter,
            path
        );

        if (!found ||
            path.status != NavMeshPathStatus.PathComplete ||
            path.corners.Length < 2)
        {
            Debug.LogWarning(
                "【MinimapRoute】ゴールまでの" +
                "完全なルートが見つかりません。"
            );

            HideRouteImmediately();
            return;
        }

        // ==========================
        // 曲がり角を取得
        // ==========================

        Vector3[] corners = path.corners;
        int segmentCount = corners.Length - 1;

        Vector3[] centerStart =
            new Vector3[segmentCount];

        Vector3[] centerEnd =
            new Vector3[segmentCount];

        // ==========================
        // 各通路の中央を計算
        // ==========================

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 start = corners[i];
            Vector3 end = corners[i + 1];

            Vector3 right =
                GetRightDirection(start, end);

            centerStart[i] = GetCenterPosition(
                Vector3.Lerp(start, end, 0.25f),
                right
            );

            centerEnd[i] = GetCenterPosition(
                Vector3.Lerp(start, end, 0.75f),
                right
            );
        }

        // ==========================
        // 曲がり角の中央位置
        // ==========================

        Vector3[] turnPoints =
            new Vector3[corners.Length];

        turnPoints[0] = GetCenterPosition(
            corners[0],
            GetRightDirection(
                corners[0],
                corners[1]
            )
        );

        int last = corners.Length - 1;

        turnPoints[last] = GetCenterPosition(
            corners[last],
            GetRightDirection(
                corners[last - 1],
                corners[last]
            )
        );

        for (int i = 1; i < last; i++)
        {
            Vector3 intersection;

            bool success = TryGetIntersection(
                centerStart[i - 1],
                centerEnd[i - 1],
                centerStart[i],
                centerEnd[i],
                out intersection
            );

            if (success &&
                Vector3.Distance(
                    intersection,
                    corners[i]
                ) <= maxCornerOffset)
            {
                intersection.y = corners[i].y;
                turnPoints[i] = intersection;
            }
            else
            {
                Vector3 safePoint = (
                    centerEnd[i - 1] +
                    centerStart[i]
                ) * 0.5f;

                safePoint.y = corners[i].y;
                turnPoints[i] = safePoint;
            }
        }

        // ==========================
        // ルートの点を作成
        // ==========================

        List<Vector3> routePoints =
            new List<Vector3>();

        int subdivisions =
            Mathf.Max(1, pointsPerSegment);

        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 start = turnPoints[i];
            Vector3 end = turnPoints[i + 1];

            for (int j = 0; j < subdivisions; j++)
            {
                float t =
                    (float)j / subdivisions;

                Vector3 point =
                    Vector3.Lerp(start, end, t);

                routePoints.Add(point);
            }
        }

        routePoints.Add(turnPoints[last]);

        // ==========================
        // LineRendererへ反映
        // ==========================

        routeLine.startWidth = lineWidth;
        routeLine.endWidth = lineWidth;

        routeLine.positionCount =
            routePoints.Count;

        for (int i = 0; i < routePoints.Count; i++)
        {
            Vector3 pos = routePoints[i];

            pos.y += heightOffset;

            routeLine.SetPosition(i, pos);
        }

        routeLine.enabled = true;

        Debug.Log(
            "【MinimapRoute】rootのNavMeshを参照して" +
            "ルートを表示しました。"
        );

        // 前の非表示処理を停止
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        // 新しく表示時間を開始
        hideCoroutine =
            StartCoroutine(HideRoute());
    }

    // ==========================
    // 通路の左右方向
    // ==========================

    private Vector3 GetRightDirection(
        Vector3 start,
        Vector3 end)
    {
        Vector3 direction = end - start;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return Vector3.right;
        }

        direction.Normalize();

        return Vector3.Cross(
            Vector3.up,
            direction
        ).normalized;
    }

    // ==========================
    // 左右の壁から中央を計算
    // ==========================

    private Vector3 GetCenterPosition(
        Vector3 position,
        Vector3 right)
    {
        // Wall Layerが未設定なら補正しない
        if (wallLayer.value == 0)
        {
            return position;
        }

        Vector3 origin =
            position + Vector3.up * wallCheckHeight;

        RaycastHit leftHit;
        RaycastHit rightHit;

        bool leftFound = Physics.Raycast(
            origin,
            -right,
            out leftHit,
            rayDistance,
            wallLayer,
            QueryTriggerInteraction.Ignore
        );

        bool rightFound = Physics.Raycast(
            origin,
            right,
            out rightHit,
            rayDistance,
            wallLayer,
            QueryTriggerInteraction.Ignore
        );

        if (leftFound && rightFound)
        {
            Vector3 center = (
                leftHit.point + rightHit.point
            ) * 0.5f;

            center.y = position.y;
            return center;
        }

        return position;
    }

    // ==========================
    // XZ平面で交点を計算
    // ==========================

    private bool TryGetIntersection(
        Vector3 a1,
        Vector3 a2,
        Vector3 b1,
        Vector3 b2,
        out Vector3 intersection)
    {
        intersection = Vector3.zero;

        float dx1 = a2.x - a1.x;
        float dz1 = a2.z - a1.z;

        float dx2 = b2.x - b1.x;
        float dz2 = b2.z - b1.z;

        float denominator =
            dx1 * dz2 - dz1 * dx2;

        if (Mathf.Abs(denominator) < 0.001f)
        {
            return false;
        }

        float dx = b1.x - a1.x;
        float dz = b1.z - a1.z;

        float t =
            (dx * dz2 - dz * dx2) / denominator;

        intersection = new Vector3(
            a1.x + t * dx1,
            a1.y,
            a1.z + t * dz1
        );

        return true;
    }

    // ==========================
    // 一定時間後に非表示
    // ==========================

    private IEnumerator HideRoute()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, displayTime)
        );

        if (routeLine != null)
        {
            routeLine.enabled = false;
        }

        hideCoroutine = null;
    }

    // ==========================
    // 古いルートを即座に消す
    // ==========================

    private void HideRouteImmediately()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (routeLine != null)
        {
            routeLine.enabled = false;
            routeLine.positionCount = 0;
        }
    }

    private void OnDisable()
    {
        HideRouteImmediately();
    }
}
