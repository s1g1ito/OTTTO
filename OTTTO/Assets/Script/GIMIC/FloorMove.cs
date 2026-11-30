
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

// MazeNavMeshAutoBuilder(1000)より先に実行する
[DefaultExecutionOrder(900)]
public class FloorMove : MonoBehaviour
{
    [Header("床の設定")]
    public GameObject[] floors;

    [Header("落とし穴の数")]
    [Min(0)]
    public int holeCount = 5;

    [Header("落とし穴の時間")]
    public float hideTime = 3f;
    public float showTime = 3f;

    [Header("NavMesh設定")]
    [SerializeField]
    private NavMeshSurface navMeshSurface;

    [SerializeField]
    private Transform mazeRoot;

    [Header("デバッグ")]
    [SerializeField]
    private bool showDebugLog = true;

    private List<int> holeIndexes = new List<int>();

    private Coroutine floorCoroutine;

    // NavMesh生成待ち
    private bool waitingForNavMesh = true;

    // NavMesh生成前のデータ
    private NavMeshData dataBeforeBuild;

    // 最後に検知した迷路のID
    private int lastMazeCellId = 0;

    // 待機開始情報
    private int waitStartFrame;
    private float waitStartTime;

    private bool warningDisplayed = false;

    // ==============================
    // Awake
    // ==============================

    private void Awake()
    {
        // NavMesh生成前に床を全表示する
        ShowAllFloors();
    }

    // ==============================
    // Start
    // ==============================

    private void Start()
    {
        FindReferences();

        lastMazeCellId = GetMazeCellId();

        // NavMesh生成待ち開始
        PrepareForNavMeshBake();
    }

    // ==============================
    // NavMesh参照取得
    // ==============================

    private void FindReferences()
    {
        if (navMeshSurface == null)
        {
            GameObject rootObject =
                GameObject.Find("root");

            if (rootObject != null)
            {
                navMeshSurface =
                    rootObject.GetComponent<NavMeshSurface>();
            }
        }

        if (mazeRoot == null &&
            navMeshSurface != null)
        {
            mazeRoot = navMeshSurface.transform;
        }
    }

    // ==============================
    // 現在の迷路を識別
    // ==============================

    private int GetMazeCellId()
    {
        if (mazeRoot == null ||
            mazeRoot.childCount == 0)
        {
            return 0;
        }

        // 生成した迷路セルはrootの子に追加される
        Transform lastCell =
            mazeRoot.GetChild(
                mazeRoot.childCount - 1
            );

        if (lastCell == null)
        {
            return 0;
        }

        return lastCell.gameObject.GetInstanceID();
    }

    // ==============================
    // LateUpdate
    // ==============================

    private void LateUpdate()
    {
        FindReferences();

        // ==============================
        // 迷路が再生成されたか確認
        // ==============================

        int currentMazeId = GetMazeCellId();

        if (currentMazeId != 0 &&
            currentMazeId != lastMazeCellId)
        {
            lastMazeCellId = currentMazeId;

            if (showDebugLog)
            {
                Debug.Log(
                    "【FloorMove】迷路の再生成を検知しました"
                );
            }

            // NavMesh再生成前に床を戻す
            PrepareForNavMeshBake();
        }

        // ==============================
        // NavMesh生成待ち
        // ==============================

        if (!waitingForNavMesh)
        {
            return;
        }

        if (navMeshSurface == null ||
            !navMeshSurface.isActiveAndEnabled)
        {
            return;
        }

        NavMeshData currentData =
            navMeshSurface.navMeshData;

        // 開始したフレームでは判定しない
        if (Time.frameCount <= waitStartFrame)
        {
            return;
        }

        // NavMeshデータが新しくなったか確認
        if (currentData != null &&
            currentData != dataBeforeBuild)
        {
            OnNavMeshBuildCompleted();
            return;
        }

        // 長時間生成されない場合は警告
        if (!warningDisplayed &&
            Time.unscaledTime - waitStartTime > 10f)
        {
            warningDisplayed = true;

            Debug.LogWarning(
                "【FloorMove】NavMeshの再生成を" +
                "確認できません。" +
                "床は全表示のまま待機します。"
            );
        }
    }

    // ==============================
    // NavMesh生成前の準備
    // ==============================

    public void PrepareForNavMeshBake()
    {
        FindReferences();

        // 落とし穴の動作を停止
        if (floorCoroutine != null)
        {
            StopCoroutine(floorCoroutine);
            floorCoroutine = null;
        }

        // 選択済みの落とし穴をリセット
        holeIndexes.Clear();

        // 全ての床を表示
        ShowAllFloors();

        // Colliderの状態を反映
        Physics.SyncTransforms();

        // NavMesh生成前のデータを保存
        dataBeforeBuild =
            navMeshSurface != null
            ? navMeshSurface.navMeshData
            : null;

        waitingForNavMesh = true;
        waitStartFrame = Time.frameCount;
        waitStartTime = Time.unscaledTime;
        warningDisplayed = false;

        if (showDebugLog)
        {
            Debug.Log(
                "【FloorMove】全ての床を表示。" +
                "NavMesh生成を待機します。"
            );
        }
    }

    // ==============================
    // NavMesh生成完了
    // ==============================

    private void OnNavMeshBuildCompleted()
    {
        waitingForNavMesh = false;

        if (showDebugLog)
        {
            Debug.Log(
                "【FloorMove】NavMesh生成完了を検知！"
            );
        }

        // ランダムに落とし穴を選択
        if (!SetRandomHoles())
        {
            return;
        }

        if (holeCount <= 0)
        {
            if (showDebugLog)
            {
                Debug.Log(
                    "【FloorMove】Hole Countが0のため" +
                    "落とし穴は動作しません"
                );
            }

            return;
        }

        // NavMesh完成後に落とし穴を開始
        floorCoroutine =
            StartCoroutine(FloorActive());

        if (showDebugLog)
        {
            Debug.Log(
                "【FloorMove】落とし穴の動作開始！"
            );
        }
    }

    // ==============================
    // 全ての床を表示する
    // ==============================

    private void ShowAllFloors()
    {
        if (floors == null)
        {
            return;
        }

        foreach (GameObject floor in floors)
        {
            if (floor != null &&
                !floor.activeSelf)
            {
                floor.SetActive(true);
            }
        }
    }

    // ==============================
    // ランダムな落とし穴を選ぶ
    // ==============================

    private bool SetRandomHoles()
    {
        holeIndexes.Clear();

        if (floors == null)
        {
            Debug.LogError(
                "【FloorMove】Floorsが設定されていません"
            );

            return false;
        }

        // 登録されている有効な床を取得
        List<int> indexes = new List<int>();

        for (int i = 0; i < floors.Length; i++)
        {
            if (floors[i] != null)
            {
                indexes.Add(i);
            }
        }

        if (indexes.Count < holeCount)
        {
            Debug.LogError(
                "【FloorMove】床の数が足りません。" +
                "登録数：" + indexes.Count +
                " 必要数：" + holeCount
            );

            return false;
        }

        // ランダムシャッフル
        for (int i = 0; i < indexes.Count; i++)
        {
            int randomIndex =
                Random.Range(i, indexes.Count);

            int temp = indexes[i];

            indexes[i] = indexes[randomIndex];
            indexes[randomIndex] = temp;
        }

        // 指定数だけ選択
        for (int i = 0; i < holeCount; i++)
        {
            int index = indexes[i];

            holeIndexes.Add(index);

            if (showDebugLog)
            {
                Debug.Log(
                    "【FloorMove】落とし穴：" +
                    floors[index].name
                );
            }
        }

        return true;
    }

    // ==============================
    // 落とし穴を繰り返し動かす
    // ==============================

    private IEnumerator FloorActive()
    {
        while (true)
        {
            // 床を消す
            foreach (int index in holeIndexes)
            {
                if (index >= 0 &&
                    index < floors.Length &&
                    floors[index] != null)
                {
                    floors[index].SetActive(false);
                }
            }

            // 消えている時間
            yield return new WaitForSeconds(
                Mathf.Max(0.02f, hideTime)
            );

            // 床を戻す
            foreach (int index in holeIndexes)
            {
                if (index >= 0 &&
                    index < floors.Length &&
                    floors[index] != null)
                {
                    floors[index].SetActive(true);
                }
            }

            // 表示している時間
            yield return new WaitForSeconds(
                Mathf.Max(0.02f, showTime)
            );
        }
    }

    // ==============================
    // スクリプト停止時
    // ==============================

    private void OnDisable()
    {
        if (floorCoroutine != null)
        {
            StopCoroutine(floorCoroutine);
            floorCoroutine = null;
        }

        ShowAllFloors();
    }
}
