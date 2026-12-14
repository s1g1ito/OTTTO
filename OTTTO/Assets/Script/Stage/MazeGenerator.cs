
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class MazeGenerator : MonoBehaviour
{
    [Min(1)] public int width = 10;
    [Min(1)] public int height = 10;

    [Range(0f, 1f)]
    [SerializeField] private float extraWallRemovalRate = 0.1f;

    private System.Random random = new System.Random();
    private MazeCellModel[,] maze;

    public GameObject mazeCellPrefab;

    [SerializeField] private Transform root;
    [SerializeField] private float cellScale = 5f;

    [SerializeField] private Transform player;
    private Transform startPoint;
    [SerializeField] private float playerHeight = 1f;

    [SerializeField] private Transform goal;
    [SerializeField] private float goalHeight = 0f;

    private GoalWallSide goalWallSide = GoalWallSide.Top;

    [SerializeField] private bool removeGoalWall = true;

    [SerializeField] private float goalInset = 0f;
    [SerializeField] private bool rotateGoalTowardMaze = true;

    [SerializeField] private bool enableKeyBoxGimmick = true;
    [SerializeField] private PlateCheak pressurePlate;
    [SerializeField] private Rigidbody keyBox;
    [SerializeField] private Transform keyBoxStartPoint;

    private Vector3 initialKeyBoxPosition;
    private Quaternion initialKeyBoxRotation;

    [SerializeField]
    private bool randomizeKeyBoxPosition = true;

    [Tooltip("床の上面から箱の中心までの高さ")]
    [SerializeField]
    private float keyBoxSpawnHeight = 1f;

    [Tooltip("スタートマスには箱を配置しない")]
    [SerializeField]
    private bool excludeKeyBoxStartCell = true;

    [Tooltip("ゴールマスには箱を配置しない")]
    [SerializeField]
    private bool excludeKeyBoxGoalCell = true;

    [Tooltip("箱の配置を試す最大回数")]
    [Min(1)]
    [SerializeField]
    private int maxKeyBoxSpawnAttempts = 150;

    [SerializeField]
    private bool teleportFallenKeyBox = true;

    [SerializeField]
    private float keyBoxFallHeight = -5f;

    [Tooltip("床のRaycastに使用するLayer")]
    [SerializeField]
    private LayerMask keyBoxGroundMask = ~0;

    [Tooltip("FloorMoveに登録された床を優先して確認")]
    [SerializeField]
    private FloorMove floorMove;

    [SerializeField]
    private bool randomizePuzzlePieces = false;

    [SerializeField]
    private Transform puzzlePieceSourceRoot;

    [SerializeField]
    private Transform puzzlePiecesSpawnRoot;

    private float puzzlePieceHeight = 1f;

    private bool excludeStartCell = true;
    private bool excludeGoalCell = true;

    private List<GameObject> puzzlePieceTemplates =
        new List<GameObject>();

    private List<GameObject> spawnedPuzzlePieces =
        new List<GameObject>();

    [SerializeField] private bool enableCodeGimmick = true;
    [SerializeField] private Transform codeManager;
    [SerializeField] private GameObject codeTrigger;
    [SerializeField] private float codeWallHeight = 1.5f;
    [SerializeField] private float codeWallOffset = 0.05f;

    [SerializeField] private bool randomizeBallGimmicks = true;
    [SerializeField] private GameObject ballPrefab;
    [Min(0)][SerializeField] private int ballSpawnCount = 1;
    [Min(0.1f)][SerializeField] private float ballSpawnHeight = 5f;

    [SerializeField] private bool randomizeSpiderGimmicks = false;
    [SerializeField] private GameObject spiderPrefab;
    [Min(0)][SerializeField] private int spiderGroupCount = 1;
    [Min(1)][SerializeField] private int spidersPerGroup = 3;
    [Min(0.1f)][SerializeField] private float spiderSpawnHeight = 5.5f;
    [SerializeField] private NavMeshSurface spiderNavMeshSurface;
    private readonly HashSet<Vector2Int> ballReservedCells = new HashSet<Vector2Int>();

    private enum GoalWallSide
    {
        Top,
        Right
    }

    // =====================================
    // Awake
    // =====================================

    private void Awake()
    {
        if (keyBox != null)
        {
            initialKeyBoxPosition = keyBox.position;
            initialKeyBoxRotation = keyBox.rotation;
        }

        if (floorMove == null)
        {
            floorMove =
                FindFirstObjectByType<FloorMove>();
        }

        InitializePuzzlePieces();
    }

    // =====================================
    // Start
    // =====================================
    private void Start()
    {
        GenerateMaze();
    }

    // =====================================
    // Update
    // KeyBoxが落下したらランダム再配置
    // =====================================

    private void Update()
    {
        if (!enableKeyBoxGimmick || !teleportFallenKeyBox ||
            keyBox == null ||
            !keyBox.gameObject.activeInHierarchy)
        {
            return;
        }

        // プレイヤーが持っている箱は
        // 落下判定によるワープ対象から除外する
        if (player != null &&
            keyBox.transform.IsChildOf(player))
        {
            return;
        }

        if (keyBox.position.y < keyBoxFallHeight)
        {
            Debug.Log(
                "【MazeGenerator】" +
                "KeyBoxの落下を検知しました"
            );

            PlaceKeyBoxRandomly(true);
        }
    }

    // =====================================
    // パズルピースの生成元を登録
    // =====================================

    private void InitializePuzzlePieces()
    {
        if (!randomizePuzzlePieces)
        {
            return;
        }

        if (puzzlePieceSourceRoot == null)
        {
            Debug.LogWarning(
                "Puzzle Piece Source Rootが未設定です"
            );
            return;
        }

        puzzlePieceTemplates.Clear();

        foreach (Transform child in puzzlePieceSourceRoot)
        {
            puzzlePieceTemplates.Add(child.gameObject);
            child.gameObject.SetActive(false);
        }

        Debug.Log(
            "パズルピースの生成元を" +
            puzzlePieceTemplates.Count +
            "個登録しました"
        );
    }

    // =====================================
    // 古い迷路を削除
    // =====================================

    public void ClearMaze()
    {
        if (root == null)
        {
            return;
        }

        List<GameObject> objects =
            new List<GameObject>();

        foreach (Transform child in root)
        {
            objects.Add(child.gameObject);
        }

        foreach (GameObject obj in objects)
        {
            if (Application.isPlaying)
            {
                obj.SetActive(false);
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }
    }

    // =====================================
    // 迷路生成
    // =====================================
    public void GenerateMaze()
    {
        if (width <= 0 ||
            height <= 0 ||
            root == null ||
            mazeCellPrefab == null ||
            cellScale <= 0f)
        {
            Debug.LogError(
                "MazeGeneratorの設定を確認してください"
            );
            return;
        }

        if (IsInsideMazeRoot(player) ||
            IsInsideMazeRoot(startPoint) ||
            IsInsideMazeRoot(goal) ||
            IsInsideMazeRoot(keyBoxStartPoint) ||
            (pressurePlate != null &&
             IsInsideMazeRoot(pressurePlate.transform)) ||
            (keyBox != null &&
             IsInsideMazeRoot(keyBox.transform)) ||
            IsInsideMazeRoot(puzzlePieceSourceRoot) ||
            IsInsideMazeRoot(puzzlePiecesSpawnRoot))
        {
            Debug.LogError(
                "Player、Goal、ギミック類を" +
                "MazeRootの子にしないでください"
            );
            return;
        }

        ApplyGimmickVisibility();
        ClearMaze();
        ClearSpawnedPuzzlePieces();

        maze = new MazeCellModel[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = new MazeCellModel();
            }
        }

        GenerateMazePath(0, 0);
        RemoveExtraWalls();

        if (removeGoalWall)
        {
            RemoveGoalWall();
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = new Vector3(
                    x * cellScale,
                    0f,
                    y * cellScale
                );

                GameObject obj = Instantiate(
                    mazeCellPrefab,
                    position,
                    Quaternion.identity,
                    root
                );

                MazeCell cell =
                    obj.GetComponent<MazeCell>();

                if (cell == null)
                {
                    Debug.LogError(
                        "MazeCellが設定されていません"
                    );
                    continue;
                }

                cell.transform.localScale *= cellScale;
                cell.name = $"{x}-{y}";
                cell.Setup(maze[x, y]);
            }
        }

        SetStartAndGoal();

        // 生成したColliderの位置を反映
        Physics.SyncTransforms();

        // 箱のランダム配置もここで実行
        if (enableKeyBoxGimmick) ResetGimmick();

        if (randomizePuzzlePieces)
        {
            RandomizePuzzlePieces();
        }

        Physics.SyncTransforms();

        if (enableCodeGimmick) PlaceCodeOnWall();
        Physics.SyncTransforms();
        ballReservedCells.Clear();
        SpawnBallGimmicks();
        SpawnSpiderGimmicks();

        Debug.Log(
            "迷路とギミックを生成しました"
        );
    }

    // =====================================
    // 迷路再生成
    // =====================================

    public void RestartMaze()
    {
        Debug.Log("迷路を再生成します");
        GenerateMaze();
    }

    private bool IsInsideMazeRoot(Transform target)
    {
        if (target == null || root == null)
        {
            return false;
        }

        return target == root ||
               target.IsChildOf(root);
    }

    // =====================================
    // 深さ優先探索
    // =====================================

    private void GenerateMazePath(int x, int y)
    {
        MazeCellModel currentCell = maze[x, y];
        currentCell.visited = true;

        foreach (var direction in ShuffleDirections())
        {
            int newX = x + direction.Item1;
            int newY = y + direction.Item2;

            if (newX >= 0 &&
                newY >= 0 &&
                newX < width &&
                newY < height)
            {
                MazeCellModel neighbourCell =
                    maze[newX, newY];

                if (!neighbourCell.visited)
                {
                    neighbourCell.visited = true;

                    currentCell.RemoveWall(direction.Item3);
                    neighbourCell.RemoveWall(direction.Item4);

                    GenerateMazePath(newX, newY);
                }
            }
        }
    }

    private List<(int, int, MazeCellModel.Wall, MazeCellModel.Wall)>
        ShuffleDirections()
    {
        List<(int, int, MazeCellModel.Wall, MazeCellModel.Wall)>
            directions =
            new List<(int, int, MazeCellModel.Wall, MazeCellModel.Wall)>
        {
            (0, 1,
                MazeCellModel.Wall.Top,
                MazeCellModel.Wall.Bottom),

            (0, -1,
                MazeCellModel.Wall.Bottom,
                MazeCellModel.Wall.Top),

            (-1, 0,
                MazeCellModel.Wall.Left,
                MazeCellModel.Wall.Right),

            (1, 0,
                MazeCellModel.Wall.Right,
                MazeCellModel.Wall.Left)
        };

        for (int i = 0; i < directions.Count; i++)
        {
            var temp = directions[i];

            int randomIndex =
                random.Next(i, directions.Count);

            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }

        return directions;
    }

    // =====================================
    // 内部の壁を追加撤去してループを作る
    // =====================================
    private void RemoveExtraWalls()
    {
        float rate = Mathf.Clamp01(extraWallRemovalRate);
        if (rate <= 0f) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 右隣との壁（外周は対象外）
                if (x + 1 < width &&
                    maze[x, y].HasWall(MazeCellModel.Wall.Right) &&
                    maze[x + 1, y].HasWall(MazeCellModel.Wall.Left) &&
                    random.NextDouble() < rate)
                {
                    maze[x, y].RemoveWall(MazeCellModel.Wall.Right);
                    maze[x + 1, y].RemoveWall(MazeCellModel.Wall.Left);
                }

                // 上隣との壁（外周は対象外）
                if (y + 1 < height &&
                    maze[x, y].HasWall(MazeCellModel.Wall.Top) &&
                    maze[x, y + 1].HasWall(MazeCellModel.Wall.Bottom) &&
                    random.NextDouble() < rate)
                {
                    maze[x, y].RemoveWall(MazeCellModel.Wall.Top);
                    maze[x, y + 1].RemoveWall(MazeCellModel.Wall.Bottom);
                }
            }
        }
    }

    // =====================================
    // ゴールの外壁を削除
    // =====================================

    private void RemoveGoalWall()
    {
        MazeCellModel goalCell =
            maze[width - 1, height - 1];

        if (goalWallSide == GoalWallSide.Top)
        {
            goalCell.RemoveWall(
                MazeCellModel.Wall.Top
            );
        }
        else
        {
            goalCell.RemoveWall(
                MazeCellModel.Wall.Right
            );
        }
    }

    // =====================================
    // プレイヤーとゴール配置
    // =====================================
    private void SetStartAndGoal()
    {
        Vector3 startPosition = new Vector3(
            0f,
            playerHeight,
            0f
        );

        if (startPoint != null)
        {
            startPoint.position = startPosition;
        }

        SetPlayerPosition(startPosition);
        SetGoalPosition();
    }

    private void SetPlayerPosition(Vector3 position)
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player == null)
        {
            Debug.LogWarning(
                "Playerが設定されていません"
            );
            return;
        }

        Rigidbody rb =
            player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            rb.position = position;
        }
        else
        {
            player.position = position;
        }
    }
    private void SetGoalPosition()
    {
        if (goal == null)
        {
            Debug.LogWarning(
                "Goalが設定されていません"
            );
            return;
        }

        Vector3 goalCellCenter = new Vector3(
            (width - 1) * cellScale,
            0f,
            (height - 1) * cellScale
        );

        Vector3 wallDirection =
            goalWallSide == GoalWallSide.Top
            ? Vector3.forward
            : Vector3.right;

        Vector3 wallPosition =
            goalCellCenter +
            wallDirection * (cellScale / 2f);

        wallPosition -= wallDirection * goalInset;
        wallPosition.y = goalHeight;

        goal.position = wallPosition;

        if (rotateGoalTowardMaze)
        {
            goal.rotation = Quaternion.LookRotation(
                -wallDirection,
                Vector3.up
            );
        }

        DoorMove[] doors =
            goal.GetComponentsInChildren<DoorMove>(true);

        foreach (DoorMove door in doors)
        {
            bool isChild =
                door.transform != goal;

            door.InitializeDoor(isChild);
        }

        Debug.Log(
            "ゴールを配置しました：" + wallPosition
        );
    }

    // =====================================
    // 感圧板・箱の初期化
    // =====================================
    private void ApplyGimmickVisibility()
    {
        if (keyBox != null) keyBox.gameObject.SetActive(enableKeyBoxGimmick);
        if (pressurePlate != null) pressurePlate.gameObject.SetActive(enableKeyBoxGimmick);
        if (codeManager != null)
        {
            codeManager.gameObject.SetActive(enableCodeGimmick);
            Transform codeText = codeManager.parent != null ? codeManager.parent.Find("Code") : null;
            if (codeText != null) codeText.gameObject.SetActive(enableCodeGimmick);
        }
        if (codeTrigger != null) codeTrigger.SetActive(enableCodeGimmick);
    }

    private void ResetGimmick()
    {
        PlacePressurePlate();
        Physics.SyncTransforms();
        if (keyBox != null)
        {
            // まず通常の初期位置へ戻す
            ResetKeyBoxToStart();

            // ランダム配置が有効なら
            // 新しい迷路のどこかへ移動
            if (randomizeKeyBoxPosition)
            {
                PlaceKeyBoxRandomly(false);
            }
        }

        if (pressurePlate != null)
        {
            pressurePlate.ResetPlate();
        }
    }

    // =====================================
    // 箱を通常の初期位置へ戻す
    // =====================================

    private void PlacePressurePlate()
    {
        if (pressurePlate == null) return;

        Vector3 position = pressurePlate.transform.position;
        position.x = (width - 1) * cellScale;
        position.z = (height - 1) * cellScale;
        pressurePlate.transform.position = position;
    }

    private void ResetKeyBoxToStart()
    {
        if (keyBox == null)
        {
            return;
        }

        Vector3 position =
            keyBoxStartPoint != null
            ? keyBoxStartPoint.position
            : initialKeyBoxPosition;

        Quaternion rotation =
            keyBoxStartPoint != null
            ? keyBoxStartPoint.rotation
            : initialKeyBoxRotation;

        TeleportKeyBox(position, rotation);
    }

    // =====================================
    // KeyBoxを迷路内にランダム配置
    // =====================================

    private void PlaceKeyBoxRandomly(bool isFallRecovery)
    {
        if (keyBox == null)
        {
            return;
        }

        if (floorMove == null)
        {
            floorMove =
                FindFirstObjectByType<FloorMove>();
        }

        if (width <= 0 ||
            height <= 0 ||
            cellScale <= 0f)
        {
            Debug.LogError(
                "【MazeGenerator】迷路設定が不正です"
            );
            return;
        }

        // 配置可能なマスの一覧
        List<Vector2Int> cells =
            new List<Vector2Int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // スタートを除外
                if (excludeKeyBoxStartCell &&
                    x == 0 &&
                    y == 0)
                {
                    continue;
                }

                // ゴールを除外
                if (excludeKeyBoxGoalCell &&
                    x == width - 1 &&
                    y == height - 1)
                {
                    continue;
                }

                if (pressurePlate != null &&
                    BallSameCell(pressurePlate.transform, new Vector2Int(x, y)))
                {
                    continue;
                }

                cells.Add(new Vector2Int(x, y));
            }
        }

        // ランダムに並び替える
        for (int i = 0; i < cells.Count; i++)
        {
            int randomIndex =
                random.Next(i, cells.Count);

            Vector2Int temp = cells[i];

            cells[i] = cells[randomIndex];
            cells[randomIndex] = temp;
        }

        int attempts = Mathf.Min(
            cells.Count,
            Mathf.Max(1, maxKeyBoxSpawnAttempts)
        );

        // 最初に有効な床が見つかった場所を使う
        for (int i = 0; i < attempts; i++)
        {
            Vector2Int cell = cells[i];

            Vector3 cellCenter = new Vector3(
                cell.x * cellScale,
                0f,
                cell.y * cellScale
            );

            // 落下復帰時は、同じマスを避ける
            if (isFallRecovery)
            {
                Vector2 currentPosition = new Vector2(
                    keyBox.position.x,
                    keyBox.position.z
                );

                Vector2 candidatePosition = new Vector2(
                    cellCenter.x,
                    cellCenter.z
                );

                if (Vector2.Distance(
                    currentPosition,
                    candidatePosition
                ) < cellScale * 0.5f)
                {
                    continue;
                }
            }

            // 床が存在するか確認
            if (!TryGetValidFloorHeight(
                cellCenter,
                out float groundHeight))
            {
                continue;
            }

            // 箱を床の少し上に配置
            Vector3 spawnPosition = new Vector3(
                cellCenter.x,
                groundHeight + keyBoxSpawnHeight,
                cellCenter.z
            );

            TeleportKeyBox(
                spawnPosition,
                initialKeyBoxRotation
            );

            Debug.Log(
                "【MazeGenerator】" +
                (isFallRecovery
                    ? "落下したKeyBoxをランダム復帰："
                    : "KeyBoxをランダム配置：") +
                spawnPosition
            );

            return;
        }

        // 安全な床が見つからなかった場合
        Debug.LogWarning(
            "【MazeGenerator】" +
            "安全な床が見つかりませんでした。" +
            "KeyBoxを初期位置に戻します。"
        );

        ResetKeyBoxToStart();
    }

    // =====================================
    // 指定したマスに床があるか確認
    // =====================================

    private bool TryGetValidFloorHeight(
        Vector3 cellCenter,
        out float groundHeight)
    {
        groundHeight = 0f;

        // 床の上から下向きにRaycast
        Vector3 origin =
            cellCenter + Vector3.up * 5f;

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            Vector3.down,
            15f,
            keyBoxGroundMask,
            QueryTriggerInteraction.Ignore
        );

        bool found = false;
        float closestFloorHeight = float.NegativeInfinity;

        foreach (RaycastHit hit in hits)
        {
            Collider col = hit.collider;

            if (col == null)
            {
                continue;
            }

            // 箱自身のColliderは除外
            if (keyBox != null &&
                (col.transform == keyBox.transform ||
                 col.transform.IsChildOf(
                     keyBox.transform)))
            {
                continue;
            }

            // PlayerのColliderは除外
            if (player != null &&
                (col.transform == player ||
                 col.transform.IsChildOf(player)))
            {
                continue;
            }

            // 水平に近い床だけ採用
            if (hit.normal.y < 0.7f)
            {
                continue;
            }

            // 迷路の床面から大きく離れた
            // 高いオブジェクトは除外
            if (Mathf.Abs(hit.point.y) > 1.5f)
            {
                continue;
            }

            // FloorMoveがある場合、
            // 登録済みの有効な床に限定する
            if (!IsRegisteredActiveFloor(col))
            {
                continue;
            }

            if (!found ||
                hit.point.y > closestFloorHeight)
            {
                closestFloorHeight = hit.point.y;
                found = true;
            }
        }

        if (found)
        {
            groundHeight = closestFloorHeight;
        }

        return found;
    }

    // =====================================
    // FloorMoveの有効な床か確認
    // =====================================

    private bool IsRegisteredActiveFloor(
        Collider groundCollider)
    {
        if (floorMove == null ||
            floorMove.floors == null ||
            floorMove.floors.Length == 0)
        {
            // FloorMoveがないステージでは
            // 通常の床Colliderを利用する
            return true;
        }

        foreach (GameObject floor in floorMove.floors)
        {
            if (floor == null ||
                !floor.activeInHierarchy)
            {
                continue;
            }

            // 登録された床自身またはその子Collider
            if (groundCollider.transform == floor.transform ||
                groundCollider.transform.IsChildOf(
                    floor.transform))
            {
                return true;
            }
        }

        return false;
    }

    // =====================================
    // Rigidbodyを安全にテレポート
    // =====================================

    private void TeleportKeyBox(
        Vector3 position,
        Quaternion rotation)
    {
        if (keyBox == null)
        {
            return;
        }

        if (!keyBox.isKinematic)
        {
            keyBox.linearVelocity = Vector3.zero;
            keyBox.angularVelocity = Vector3.zero;
        }

        keyBox.position = position;
        keyBox.rotation = rotation;

        Physics.SyncTransforms();
    }

    // =====================================
    // パズルピースのランダム配置
    // =====================================

    private void RandomizePuzzlePieces()
    {
        if (puzzlePieceTemplates.Count == 0)
        {
            Debug.LogWarning(
                "パズルピースが登録されていません"
            );
            return;
        }

        Transform spawnParent =
            puzzlePiecesSpawnRoot != null
            ? puzzlePiecesSpawnRoot
            : transform;

        if (puzzlePieceSourceRoot != null &&
            (spawnParent == puzzlePieceSourceRoot ||
             spawnParent.IsChildOf(
                 puzzlePieceSourceRoot)))
        {
            Debug.LogError(
                "生成先はPuzzPieceとは別の" +
                "オブジェクトにしてください"
            );
            return;
        }

        if (!spawnParent.gameObject.activeInHierarchy)
        {
            Debug.LogError(
                "パズルピースの生成先が非アクティブです"
            );
            return;
        }

        List<Vector2Int> availableCells =
            new List<Vector2Int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (excludeStartCell &&
                    x == 0 &&
                    y == 0)
                {
                    continue;
                }

                if (excludeGoalCell &&
                    x == width - 1 &&
                    y == height - 1)
                {
                    continue;
                }

                availableCells.Add(
                    new Vector2Int(x, y)
                );
            }
        }

        if (availableCells.Count <
            puzzlePieceTemplates.Count)
        {
            Debug.LogError(
                "パズルピースを配置するマスが不足しています"
            );
            return;
        }

        for (int i = 0; i < availableCells.Count; i++)
        {
            int randomIndex =
                random.Next(i, availableCells.Count);

            Vector2Int temp = availableCells[i];

            availableCells[i] =
                availableCells[randomIndex];

            availableCells[randomIndex] = temp;
        }

        for (int i = 0; i < puzzlePieceTemplates.Count; i++)
        {
            Vector2Int cell = availableCells[i];

            Vector3 spawnPosition = new Vector3(
                cell.x * cellScale,
                puzzlePieceHeight,
                cell.y * cellScale
            );

            GameObject original =
                puzzlePieceTemplates[i];

            GameObject piece = Instantiate(
                original,
                spawnPosition,
                original.transform.rotation,
                spawnParent
            );

            piece.name =
                "PuzzlePiece_" + (i + 1);

            piece.SetActive(true);

            spawnedPuzzlePieces.Add(piece);
        }

        Debug.Log(
            "パズルピースを" +
            spawnedPuzzlePieces.Count +
            "個ランダム配置しました"
        );
    }

    // =====================================
    // 古いパズルピースを削除
    // =====================================

    private void ClearSpawnedPuzzlePieces()
    {
        foreach (GameObject piece in spawnedPuzzlePieces)
        {
            if (piece == null)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                piece.SetActive(false);
                Destroy(piece);
            }
            else
            {
                DestroyImmediate(piece);
            }
        }

        spawnedPuzzlePieces.Clear();
    }
    private void PlaceCodeOnWall()
    {
        if (codeManager == null)
        {
            Debug.LogWarning(
                "【MazeGenerator】CodeManagerが設定されていません"
            );
            return;
        }

        // -------------------------------------
        // 実際に存在する内部の壁を候補にする
        // -------------------------------------
        List<(Vector3 position, Vector3 wallDirection)> wallCandidates =
            new List<(Vector3, Vector3)>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 cellCenter = new Vector3(
                    x * cellScale,
                    0f,
                    y * cellScale
                );

                // ---------------------------------
                // 右側の壁
                // ---------------------------------
                if (x < width - 1 &&
                    maze[x, y].HasWall(MazeCellModel.Wall.Right))
                {
                    Vector3 candidatePosition =
                        cellCenter +
                        Vector3.right * (cellScale / 2f);

                    wallCandidates.Add(
                        (
                            candidatePosition,
                            Vector3.right
                        )
                    );
                }

                // ---------------------------------
                // 上側の壁
                // ---------------------------------
                if (y < height - 1 &&
                    maze[x, y].HasWall(MazeCellModel.Wall.Top))
                {
                    Vector3 candidatePosition =
                        cellCenter +
                        Vector3.forward * (cellScale / 2f);

                    wallCandidates.Add(
                        (
                            candidatePosition,
                            Vector3.forward
                        )
                    );
                }
            }
        }

        // -------------------------------------
        // 壁が見つからなかった場合
        // -------------------------------------
        if (wallCandidates.Count == 0)
        {
            Debug.LogWarning(
                "【MazeGenerator】配置できる壁が見つかりませんでした"
            );
            return;
        }

        // -------------------------------------
        // ランダムに壁を1つ選ぶ
        // -------------------------------------
        int randomIndex = random.Next(
            0,
            wallCandidates.Count
        );

        Vector3 wallPosition =
            wallCandidates[randomIndex].position;

        Vector3 wallDirection =
            wallCandidates[randomIndex].wallDirection;

        // -------------------------------------
        // 壁から迷路内部側へ少しだけ出す
        // -------------------------------------
        wallPosition -=
            wallDirection * (codeWallOffset + -0.6f);

        // 数字の高さ
        wallPosition.y = codeWallHeight;

        // -------------------------------------
        // CodeManagerを配置
        // -------------------------------------
        codeManager.position = wallPosition;

        // 壁の内側を見る
        codeManager.rotation =
            Quaternion.LookRotation(
                -wallDirection,
                Vector3.up
            );

        // -------------------------------------
        // CodeFileの中にあるCodeを取得
        // CodeManagerと同じ階層
        // -------------------------------------
        Transform codeText =
            codeManager.parent != null ? codeManager.parent.Find("Code") : null;

        if (codeText != null)
        {
            codeText.position = wallPosition;

            codeText.rotation =
                Quaternion.LookRotation(
                    -wallDirection,
                    Vector3.up
                );

            Debug.Log(
                "【MazeGenerator】Codeを壁面側に配置しました：" +
                codeText.position
            );
        }
        else
        {
            Debug.LogWarning(
                "【MazeGenerator】Codeが見つかりません"
            );
        }

        Debug.Log(
            "【MazeGenerator】暗証番号の壁をランダム選択：" +
            wallPosition
        );
    }

    // =====================================
    // 5マス以上の直線通路を検出
    // =====================================

    private List<List<Vector2Int>> FindStraightPaths()
    {
        List<List<Vector2Int>> paths =
            new List<List<Vector2Int>>();

        Vector2Int[] directions =
        {
        Vector2Int.right,
        Vector2Int.up
    };

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                foreach (Vector2Int direction in directions)
                {
                    Vector2Int start = new Vector2Int(x, y);

                    // スタート・ゴールを除外
                    if (!IsBallPathCell(start))
                        continue;

                    // 同じ直線通路の重複検出を防止
                    if (CanConnectBallPath(start, -direction) &&
                        HasBallPathSideWalls(start, direction))
                    {
                        continue;
                    }

                    List<Vector2Int> path =
                        new List<Vector2Int>();

                    Vector2Int current = start;

                    path.Add(current);

                    while (CanConnectBallPath(current, direction))
                    {
                        // 途中に分岐があれば終了
                        if (path.Count > 1 &&
                            !HasBallPathSideWalls(current, direction))
                        {
                            break;
                        }

                        current += direction;

                        path.Add(current);
                    }

                    // 5マス以上なら候補に登録
                    if (path.Count >= 5)
                    {
                        paths.Add(path);
                    }
                }
            }
        }

        return paths;
    }

    // =====================================
    // 配置可能なマスか確認
    // =====================================
    private bool IsBallPathCell(Vector2Int cell)
    {
        if (cell.x < 0 || cell.x >= width ||
            cell.y < 0 || cell.y >= height)
        {
            return false;
        }

        // スタートを除外
        if (cell.x == 0 && cell.y == 0)
            return false;

        // ゴールを除外
        if (cell.x == width - 1 &&
            cell.y == height - 1)
            return false;

        return true;
    }

    // =====================================
    // 隣のマスとつながっているか確認
    // =====================================

    private bool CanConnectBallPath(
        Vector2Int cell,
        Vector2Int direction)
    {
        Vector2Int next = cell + direction;

        if (!IsBallPathCell(cell) ||
            !IsBallPathCell(next))
        {
            return false;
        }

        MazeCellModel currentCell = maze[cell.x, cell.y];
        MazeCellModel nextCell = maze[next.x, next.y];

        if (direction == Vector2Int.right)
        {
            return
                !currentCell.HasWall(MazeCellModel.Wall.Right) &&
                !nextCell.HasWall(MazeCellModel.Wall.Left);
        }

        if (direction == Vector2Int.left)
        {
            return
                !currentCell.HasWall(MazeCellModel.Wall.Left) &&
                !nextCell.HasWall(MazeCellModel.Wall.Right);
        }

        if (direction == Vector2Int.up)
        {
            return
                !currentCell.HasWall(MazeCellModel.Wall.Top) &&
                !nextCell.HasWall(MazeCellModel.Wall.Bottom);
        }

        if (direction == Vector2Int.down)
        {
            return
                !currentCell.HasWall(MazeCellModel.Wall.Bottom) &&
                !nextCell.HasWall(MazeCellModel.Wall.Top);
        }

        return false;
    }

    // =====================================
    // 通路の左右に壁があるか確認
    // =====================================
    private bool HasBallPathSideWalls(
        Vector2Int cell,
        Vector2Int direction)
    {
        MazeCellModel model = maze[cell.x, cell.y];

        // 横方向の通路
        if (direction.x != 0)
        {
            return
                model.HasWall(MazeCellModel.Wall.Top) &&
                model.HasWall(MazeCellModel.Wall.Bottom);
        }

        // 縦方向の通路
        return
            model.HasWall(MazeCellModel.Wall.Left) &&
            model.HasWall(MazeCellModel.Wall.Right);
    }

    // =====================================
    // 直線通路の検出テスト
    // =====================================

    private void DebugStraightPaths()
    {
        List<List<Vector2Int>> paths =
            FindStraightPaths();

        Debug.Log(
            "5マス以上の直線通路：" +
            paths.Count + "箇所"
        );

        foreach (List<Vector2Int> path in paths)
        {
            Debug.Log(
                "開始：" + path[0] +
                " 終了：" + path[path.Count - 1] +
                " 長さ：" + path.Count + "マス"
            );

            // Sceneビューに検出した通路を表示
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 from = new Vector3(
                    path[i].x * cellScale,
                    1f,
                    path[i].y * cellScale
                );

                Vector3 to = new Vector3(
                    path[i + 1].x * cellScale,
                    1f,
                    path[i + 1].y * cellScale
                );

                Debug.DrawLine(
                    from,
                    to,
                    Color.red,
                    120f
                );
            }
        }
    }
    // ボールを迷路の子として生成
    private void SpawnBallGimmicks()
    {
        if (!randomizeBallGimmicks || ballSpawnCount <= 0) return;
        if (ballPrefab == null || player == null)
        {
            Debug.LogWarning("Ball Prefab または Player が未設定です");
            return;
        }
        if (ballPrefab.GetComponent<BallChase>() == null ||
            ballPrefab.GetComponent<Rigidbody>() == null)
        {
            Debug.LogError("PrefabのルートにBallChaseとRigidbodyが必要です");
            return;
        }

        BallChase settings = ballPrefab.GetComponent<BallChase>();
        if (settings.activateCells < 1 || settings.destroyCells <= settings.activateCells)
        {
            Debug.LogError("ボールの起動・消滅マス設定が不正です");
            return;
        }
        var paths = FindStraightPaths();
        var used = new HashSet<Vector2Int>();
        int count = 0;
        while (paths.Count > 0 && count < ballSpawnCount)
        {
            int index = random.Next(paths.Count);
            var path = paths[index];
            paths.RemoveAt(index);
            if (path.Count <= settings.destroyCells) continue;
            bool valid = true;
            float floorY = 0f;
            for (int i = 0; i < path.Count; i++)
            {
                Vector2Int cell = path[i];
                Vector3 center = new Vector3(cell.x * cellScale, 0, cell.y * cellScale);
                if (used.Contains(cell) || BallCellOccupied(cell) ||
                    !TryGetValidFloorHeight(center, out float y))
                {
                    valid = false;
                    break;
                }
                if (i == 0) floorY = y;
                else if (Mathf.Abs(y - floorY) > 0.15f)
                {
                    valid = false;
                    break;
                }
            }
            if (!valid) continue;
            if (random.Next(2) == 0) path.Reverse();
            Vector2Int start = path[0];
            Vector2Int end = path[path.Count - 1];
            Vector3 direction = new Vector3(end.x - start.x, 0, end.y - start.y).normalized;
            Vector3 position = new Vector3(start.x * cellScale, floorY, start.y * cellScale);
            GameObject ball = Instantiate(ballPrefab, position + Vector3.up * ballSpawnHeight,
                Quaternion.LookRotation(direction), root);
            BallChase chase = ball.GetComponent<BallChase>();
            ball.SetActive(true);
            chase.cellScale = cellScale;
            chase.Configure(player, direction, floorY, (path.Count - 1) * cellScale);
            ball.name = "BallGimmick_" + (count + 1);

            foreach (var cell in path)
            {
                used.Add(cell);
                ballReservedCells.Add(cell);
            }
            count++;
            Debug.Log($"ボール配置: {start} → {end} ({path.Count}マス)");
        }
        Debug.Log($"ボール生成数: {count}/{ballSpawnCount}");
    }

    private bool BallCellOccupied(Vector2Int cell)
    {
        if (enableKeyBoxGimmick && keyBox != null && BallSameCell(keyBox.transform, cell)) return true;
        if (enableKeyBoxGimmick && pressurePlate != null && BallSameCell(pressurePlate.transform, cell)) return true;
        foreach (GameObject piece in spawnedPuzzlePieces)
            if (piece != null && BallSameCell(piece.transform, cell)) return true;
        return false;
    }

    private bool BallSameCell(Transform target, Vector2Int cell)
    {
        return Mathf.RoundToInt(target.position.x / cellScale) == cell.x &&
               Mathf.RoundToInt(target.position.z / cellScale) == cell.y;
    }

    // クモのグループを迷路生成後に配置する
    private void SpawnSpiderGimmicks()
    {
        if (!Application.isPlaying || !randomizeSpiderGimmicks ||
            spiderGroupCount <= 0 || spidersPerGroup <= 0) return;

        if (spiderNavMeshSurface == null)
            spiderNavMeshSurface = root.GetComponent<NavMeshSurface>();

        if (spiderPrefab == null || player == null || spiderNavMeshSurface == null)
        {
            Debug.LogWarning("Spider Prefab、Player、NavMesh Surfaceを確認してください");
            return;
        }
        var prefabAgent = spiderPrefab.GetComponent<NavMeshAgent>();
        if (spiderPrefab.GetComponent<spaiderchase>() == null || prefabAgent == null ||
            prefabAgent.agentTypeID != spiderNavMeshSurface.agentTypeID)
        {
            Debug.LogError("クモPrefabのspaiderchase、NavMeshAgent、Agent Typeを確認してください");
            return;
        }

        Physics.SyncTransforms();
        spiderNavMeshSurface.BuildNavMesh();
        var filter = new NavMeshQueryFilter
        {
            agentTypeID = prefabAgent.agentTypeID,
            areaMask = prefabAgent.areaMask
        };
        var floors = new Dictionary<Vector2Int, float>();
        var navPoints = new Dictionary<Vector2Int, Vector3>();
        var candidates = new List<Vector2Int>();
        var used = new HashSet<Vector2Int>(ballReservedCells);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                var cell = new Vector2Int(x, y);
                if (!IsBallPathCell(cell) || used.Contains(cell) || BallCellOccupied(cell)) continue;
                var center = new Vector3(x * cellScale, 0f, y * cellScale);
                if (!TryGetValidFloorHeight(center, out float floor)) continue;
                center.y = floor;
                if (!NavMesh.SamplePosition(center, out NavMeshHit hit, 1f, filter)) continue;
                if (Mathf.Abs(hit.position.y - floor) > 0.5f) continue;
                floors.Add(cell, floor);
                navPoints.Add(cell, hit.position);
                candidates.Add(cell);
            }

        int count = 0;
        var path = new NavMeshPath();
        while (candidates.Count > 0 && count < spiderGroupCount)
        {
            int index = random.Next(candidates.Count);
            var center = candidates[index];
            candidates.RemoveAt(index);
            if (used.Contains(center)) continue;
            var nearby = new List<Vector2Int>();
            foreach (var cell in candidates)
            {
                if (used.Contains(cell)) continue;
                int distance = Mathf.Abs(cell.x - center.x) + Mathf.Abs(cell.y - center.y);
                if (distance < 1 || distance > 2) continue;
                if (!NavMesh.CalculatePath(navPoints[cell], navPoints[center], filter, path) ||
                    path.status != NavMeshPathStatus.PathComplete) continue;
                float length = 0f;
                var corners = path.corners;
                for (int i = 1; i < corners.Length; i++)
                    length += Vector3.Distance(corners[i - 1], corners[i]);
                if (length > cellScale * 3f) continue;
                nearby.Add(cell);
            }
            if (nearby.Count < spidersPerGroup) continue;
            var members = new spaiderchase[spidersPerGroup];
            var selected = new Vector2Int[spidersPerGroup];
            var triggerCenter = new Vector3(center.x * cellScale, floors[center] + 1.5f, center.y * cellScale);
            for (int i = 0; i < members.Length; i++)
            {
                int pick = random.Next(nearby.Count);
                var cell = nearby[pick];
                nearby.RemoveAt(pick);
                selected[i] = cell;
                Vector3 pos = navPoints[cell];
                pos.y = floors[cell] + spiderSpawnHeight;
                var obj = Instantiate(spiderPrefab, pos, spiderPrefab.transform.rotation, root);
                obj.name = $"Spider_{count + 1}_{i + 1}";
                obj.SetActive(true);
                members[i] = obj.GetComponent<spaiderchase>();
                used.Add(cell);
            }
            for (int i = 0; i < members.Length; i++)
                members[i].Configure(player, triggerCenter, floors[selected[i]], cellScale, members);
            used.Add(center);
            count++;
        }
        Debug.Log($"クモギミック生成数: {count}/{spiderGroupCount} グループ ({count * spidersPerGroup}匹)");
    }
}
