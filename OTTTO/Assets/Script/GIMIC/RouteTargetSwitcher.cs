
using UnityEngine;
using UnityEngine.Serialization;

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
    [Tooltip(
        "ルート表示中に箱を掴んだ場合だけ、" +
        "ゴールへのルートに更新します"
    )]
    [FormerlySerializedAs("autoShowGoalRouteOnGrab")]
    [SerializeField]
    private bool refreshVisibleRouteOnGrab = true;

    // 箱を一度でも掴んだか
    private bool hasGrabbedBox = false;

    // 前フレームで箱を持っていたか
    private bool wasHolding = false;

    // 最後に確認した迷路のID
    private int lastMazeId = 0;

    // ==============================
    // 初期設定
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

        // 初期状態では箱へ案内
        // ただしルートは自動表示しない
        SetRouteTarget(false);
    }

    // ==============================
    // 毎フレームの確認
    // ==============================

    private void LateUpdate()
    {
        // 迷路が再生成されたか確認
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

        // 箱の保持状態を確認
        bool isHolding = IsHoldingBox();

        // 初めて箱を掴んだ瞬間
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
    // 現在ルートが表示中か
    // ==============================

    private bool IsRouteVisible()
    {
        if (minimapRoute == null ||
            minimapRoute.routeLine == null)
        {
            return false;
        }

        LineRenderer line = minimapRoute.routeLine;

        return line.enabled &&
               line.positionCount >= 2;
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

        // 先に、ルートが表示されているかを保存
        bool wasRouteVisible =
            IsRouteVisible();

        hasGrabbedBox = true;

        Debug.Log(
            "【RouteTargetSwitcher】箱を掴みました"
        );

        // すでにルートを表示していた場合だけ
        // ゴールへのルートを再計算する
        bool shouldRefresh =
            refreshVisibleRouteOnGrab &&
            wasRouteVisible;

        SetRouteTarget(shouldRefresh);

        if (shouldRefresh)
        {
            Debug.Log(
                "【RouteTargetSwitcher】" +
                "表示中のルートをゴールへ更新しました"
            );
        }
        else
        {
            Debug.Log(
                "【RouteTargetSwitcher】" +
                "案内先をゴールに変更しました。" +
                "次にボタンを押すと表示されます"
            );
        }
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
                "目的地が未設定です"
            );
            return;
        }

        // 目的地を設定
        minimapRoute.goal = newTarget;

        // 古い目的地への線を消す
        if (minimapRoute.routeLine != null)
        {
            minimapRoute.routeLine.enabled = false;
            minimapRoute.routeLine.positionCount = 0;
        }

        // ボタンを押して表示中だった場合だけ
        // 新しい目的地へのルートを表示
        if (showRoute)
        {
            minimapRoute.ShowRoute();
        }

        Debug.Log(
            "【RouteTargetSwitcher】現在の目的地：" +
            newTarget.name
        );
    }

    // ==============================
    // 迷路再生成時のリセット
    // ==============================

    private void ResetRouteTarget()
    {
        hasGrabbedBox = false;

        // 現在の保持状態を記録する
        wasHolding = IsHoldingBox();

        // 箱への案内に戻す
        // リスポーン直後は自動表示しない
        SetRouteTarget(false);

        Debug.Log(
            "【RouteTargetSwitcher】" +
            "迷路再生成。案内先をKeyBoxに戻しました"
        );
    }

    // ==============================
    // 迷路を識別する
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
