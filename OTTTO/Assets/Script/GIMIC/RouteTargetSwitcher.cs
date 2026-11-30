
using UnityEngine;

public class RouteTargetSwitcher : MonoBehaviour
{
    [Header("ルート表示")]
    [SerializeField]
    private MinimapRoute minimapRoute;

    [Header("案内する地点")]
    [SerializeField]
    private Transform keyBox;

    [SerializeField]
    private Transform routeGoalPoint;

    [Header("プレイヤーのAnimator")]
    [SerializeField]
    private Animator playerAnimator;

    [Header("迷路再生成の検知")]
    [SerializeField]
    private Transform mazeRoot;

    [Header("ルート切り替え設定")]
    [Tooltip("箱を掴んだ瞬間にゴールへのルートを表示")]
    [SerializeField]
    private bool autoShowGoalRouteOnGrab = true;

    // 箱を一度でも掴んだか
    private bool hasGrabbedBox = false;

    // 前のフレームで箱を持っていたか
    private bool wasHolding = false;

    // 最後に確認した迷路のID
    private int lastMazeId = 0;

    // ==============================
    // Start
    // ==============================

    private void Start()
    {
        if (minimapRoute == null)
        {
            minimapRoute =
                GetComponent<MinimapRoute>();
        }

        if (playerAnimator == null &&
            minimapRoute != null &&
            minimapRoute.player != null)
        {
            playerAnimator =
                minimapRoute.player
                    .GetComponentInChildren<Animator>(true);
        }

        lastMazeId = GetMazeId();

        hasGrabbedBox = false;
        wasHolding = IsHoldingBox();

        // 最初は箱を目的地にする
        SetRouteTarget(false);
    }

    // ==============================
    // 毎フレーム確認
    // ==============================

    private void LateUpdate()
    {
        // 迷路の再生成を確認
        int currentMazeId = GetMazeId();

        if (currentMazeId != 0 &&
            lastMazeId != 0 &&
            currentMazeId != lastMazeId)
        {
            lastMazeId = currentMazeId;

            ResetRouteTarget();

            return;
        }

        if (lastMazeId == 0 &&
            currentMazeId != 0)
        {
            lastMazeId = currentMazeId;
        }

        // 箱を持っているか確認
        bool isHolding = IsHoldingBox();

        // 箱を掴んだ瞬間
        if (!hasGrabbedBox &&
            isHolding &&
            !wasHolding)
        {
            MarkBoxGrabbed();
        }

        wasHolding = isHolding;
    }

    // ==============================
    // 箱を持っているか
    // ==============================

    private bool IsHoldingBox()
    {
        if (playerAnimator == null)
        {
            return false;
        }

        return playerAnimator.GetBool("IsHolding");
    }

    // ==============================
    // 初めて箱を掴んだとき
    // ==============================

    public void MarkBoxGrabbed()
    {
        if (hasGrabbedBox)
        {
            return;
        }

        hasGrabbedBox = true;

        Debug.Log(
            "【RouteTargetSwitcher】箱を掴みました！"
        );

        // ゴールへ目的地を変更し、
        // 自動的にルートを再表示する
        SetRouteTarget(autoShowGoalRouteOnGrab);

        Debug.Log(
            "【RouteTargetSwitcher】" +
            "案内先をゴールに切り替えました"
        );
    }

    // ==============================
    // 目的地を切り替える
    // ==============================

    private void SetRouteTarget(bool showRoute)
    {
        if (minimapRoute == null)
        {
            Debug.LogError(
                "【RouteTargetSwitcher】" +
                "MinimapRouteがありません"
            );

            return;
        }

        Transform newTarget =
            hasGrabbedBox
            ? routeGoalPoint
            : keyBox;

        if (newTarget == null)
        {
            Debug.LogWarning(
                "【RouteTargetSwitcher】" +
                "目的地が設定されていません"
            );

            return;
        }

        // ルートの目的地を変更
        minimapRoute.goal = newTarget;

        Debug.Log(
            "【RouteTargetSwitcher】" +
            "現在の目的地：" +
            newTarget.name
        );

        // 古いルートを消す
        if (minimapRoute.routeLine != null)
        {
            minimapRoute.routeLine.enabled = false;
            minimapRoute.routeLine.positionCount = 0;
        }

        // 新しい目的地までルートを再計算
        if (showRoute)
        {
            Debug.Log(
                "【RouteTargetSwitcher】" +
                "ゴールへのルートを再計算します"
            );

            minimapRoute.ShowRoute();
        }
    }

    // ==============================
    // 迷路再生成時のリセット
    // ==============================

    private void ResetRouteTarget()
    {
        hasGrabbedBox = false;

        // 掴み状態の変化を再検出できるようにする
        wasHolding = IsHoldingBox();

        // 箱へのルートに戻す
        SetRouteTarget(false);

        Debug.Log(
            "【RouteTargetSwitcher】" +
            "迷路再生成！案内先をKeyBoxに戻しました"
        );
    }

    // ==============================
    // 迷路のIDを取得
    // ==============================

    private int GetMazeId()
    {
        if (mazeRoot == null ||
            mazeRoot.childCount == 0)
        {
            return 0;
        }

        return mazeRoot.GetChild(0)
            .gameObject.GetInstanceID();
    }
}
