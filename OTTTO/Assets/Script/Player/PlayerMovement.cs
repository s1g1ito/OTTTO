using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 7f;
    public float holdingMoveSpeed = 3f;

    [Header("操作反転")]
    public bool isMoveReversed = false;
    private float reverseMoveUntil = 0f;

    private Rigidbody rb;
    private InputAction moveAction;
    private Animator animator;
    private PlayerRespawn playerRespawn;

    [Header("パズルピース管理")]
    [SerializeField]
    private ItemManager itemManager;

    private bool isDead = false;
    public bool IsDead => isDead;

    [Header("死亡アニメーション")]
    [SerializeField]
    private string deathStateName = "Base Layer.Dying";

    [Min(0f)]
    public float extraWaitAfterDeathAnimation = 0f;

    [Min(1f)]
    public float maxDeathAnimationWait = 15f;

    [Header("死亡時カメラ")]
    public Camera mainCamera;

    // 斜め後ろ・上方向への移動量
    public Vector3 deathCameraOffset = new Vector3(1.5f, 2.5f, -3f);

    // カメラ移動時間
    public float deathCameraMoveDuration = 1.5f;

    // プレイヤーのどの高さを見るか
    public float deathCameraLookHeight = 0.5f;

    [Header("カメラ操作の停止")]
    [Tooltip("マウスなどでカメラを動かすスクリプトを設定")]
    public Behaviour cameraControlScript;

    private bool originalCameraControlEnabled;

    [Header("死亡時ズームアウト")]
    public float deathZoomOutFOV = 85f;
    public float deathZoomDuration = 2.5f;

    // カメラ初期状態
    private float originalFOV;
    private Vector3 originalCameraPosition;
    private Quaternion originalCameraRotation;

    // カメラがPlayerの子かどうか
    private bool cameraIsChild;

    private Coroutine cameraZoomCoroutine;
    private Coroutine cameraMoveCoroutine;

    // =========================
    // 初期設定
    // =========================

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.freezeRotation = true;
        }

        playerRespawn = GetComponent<PlayerRespawn>();

        moveAction = new InputAction(
            type: InputActionType.Value
        );

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
    }

    private void Start()
    {
        animator = GetComponentInChildren<Animator>(true);

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        SaveCameraPosition();

        // カメラ操作スクリプトの初期状態を保存
        if (cameraControlScript != null)
        {
            originalCameraControlEnabled =
                cameraControlScript.enabled;
        }

        ResetAnimation();

        isDead = false;
        isMoveReversed = false;

        if (mainCamera != null)
        {
            cameraControlScript = mainCamera.GetComponent<MouseLook>();
        }

        // 元の有効状態を保存
        if (cameraControlScript != null)
        {
            originalCameraControlEnabled = cameraControlScript.enabled;
        }
    }

    // =========================
    // カメラ初期位置保存
    // =========================

    private void SaveCameraPosition()
    {
        if (mainCamera == null)
            return;

        originalFOV = mainCamera.fieldOfView;

        cameraIsChild =
            mainCamera.transform.IsChildOf(transform);

        if (cameraIsChild)
        {
            originalCameraPosition =
                mainCamera.transform.localPosition;

            originalCameraRotation =
                mainCamera.transform.localRotation;
        }
        else
        {
            originalCameraPosition =
                mainCamera.transform.position;

            originalCameraRotation =
                mainCamera.transform.rotation;
        }
    }

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
    }

    private void OnDestroy()
    {
        if (moveAction != null)
        {
            moveAction.Dispose();
            moveAction = null;
        }
    }

    // =========================
    // 操作反転
    // =========================

    public void ReverseMove(float duration)
    {
        if (isDead)
            return;

        isMoveReversed = true;

        reverseMoveUntil = Mathf.Max(
            reverseMoveUntil,
            Time.time + duration
        );
    }

    // =========================
    // 入力・通常アニメーション
    // =========================

    private void Update()
    {
        if (isDead)
            return;

        if (isMoveReversed &&
            Time.time >= reverseMoveUntil)
        {
            isMoveReversed = false;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();

        float speed = input.magnitude;

        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }
    }

    // =========================
    // プレイヤー移動
    // =========================

    private void FixedUpdate()
    {
        if (isDead || rb == null)
            return;

        Vector2 input = moveAction.ReadValue<Vector2>();

        if (isMoveReversed)
            input = -input;

        Vector3 move =
            transform.forward * input.y +
            transform.right * input.x;

        float currentSpeed = moveSpeed;

        if (animator != null &&
            animator.GetBool("IsHolding"))
        {
            currentSpeed = holdingMoveSpeed;
        }

        rb.MovePosition(
            rb.position +
            move * currentSpeed * Time.fixedDeltaTime
        );
    }

    // =========================
    // Trigger接触
    // =========================

    private void OnTriggerEnter(Collider other)
    {
        CheckDeadlyObject(other.gameObject);
    }

    // =========================
    // 通常の衝突
    // =========================

    private void OnCollisionEnter(Collision collision)
    {
        CheckDeadlyObject(collision.gameObject);
    }

    private void CheckDeadlyObject(GameObject obj)
    {
        if (isDead)
            return;

        if (obj.CompareTag("Deadly"))
        {
            Die();
        }
    }

    // =========================
    // 死亡開始
    // =========================

    public void Die()
    {
        if (isDead)
            return;

        if (playerRespawn != null &&
            !playerRespawn.CanStartDeath)
        {
            return;
        }

        isDead = true;
        isMoveReversed = false;
        reverseMoveUntil = 0f;

        // パズルピースの所持数を初期化
        if (itemManager != null)
        {
            itemManager.ResetItems();
        }

        Debug.Log("プレイヤー死亡！");

        // カメラ操作を停止
        if (cameraControlScript != null)
        {
            cameraControlScript.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        bool animationStarted = false;

        // 死亡アニメーション
        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;

            animator.Rebind();
            animator.Update(0f);

            animator.SetFloat("Speed", 0f);
            animator.ResetTrigger("Death");

            int deathHash =
                Animator.StringToHash(deathStateName);

            if (animator.HasState(0, deathHash))
            {
                animator.Play(deathStateName, 0, 0f);
                animator.Update(0f);

                animationStarted = true;

                Debug.Log("死亡アニメーション再生開始！");
            }
            else
            {
                Debug.LogError(
                    "Animatorに死亡ステートがありません：" +
                    deathStateName
                );
            }
        }
        else
        {
            Debug.LogError("Animatorが見つかりません！");
        }

        // 死亡アニメーションを見せるため、設定に関係なくカメラ演出を行う
        if (mainCamera != null)
        {
            cameraZoomCoroutine =
                StartCoroutine(DeathCameraZoomOut());

            cameraMoveCoroutine =
                StartCoroutine(DeathCameraMove());
        }

        StartCoroutine(
            WaitForDeathAndRespawn(animationStarted)
        );
    }

    // =========================
    // 死亡時カメラ移動
    // =========================

    private IEnumerator DeathCameraMove()
    {
        Vector3 startPosition =
            mainCamera.transform.position;

        Quaternion startRotation =
            mainCamera.transform.rotation;

        // プレイヤーの斜め後ろへ移動
        Vector3 targetPosition =
            transform.position +
            transform.forward * deathCameraOffset.z +
            transform.right * deathCameraOffset.x +
            Vector3.up * deathCameraOffset.y;

        // プレイヤーの低い位置を見る
        Vector3 targetLookPosition =
            transform.position +
            Vector3.up * deathCameraLookHeight;

        // 下向きのカメラ角度を計算
        Quaternion targetRotation =
            Quaternion.LookRotation(
                targetLookPosition - targetPosition
            );

        float elapsed = 0f;

        if (deathCameraMoveDuration <= 0f)
        {
            mainCamera.transform.position = targetPosition;
            mainCamera.transform.rotation = targetRotation;

            cameraMoveCoroutine = null;
            yield break;
        }

        while (elapsed < deathCameraMoveDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / deathCameraMoveDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position =
                Vector3.Lerp(startPosition, targetPosition, t);

            mainCamera.transform.rotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        mainCamera.transform.position = targetPosition;
        mainCamera.transform.rotation = targetRotation;

        cameraMoveCoroutine = null;
    }

    // =========================
    // 死亡アニメーション終了待機
    // =========================

    private IEnumerator WaitForDeathAndRespawn(
        bool animationStarted)
    {
        if (animationStarted)
        {
            int deathHash =
                Animator.StringToHash(deathStateName);

            float startTime = Time.unscaledTime;
            float expectedDuration = 0f;

            bool enteredDeathState = false;
            bool finished = false;

            while (Time.unscaledTime - startTime <
                   maxDeathAnimationWait)
            {
                if (animator == null ||
                    !animator.isActiveAndEnabled)
                {
                    break;
                }

                AnimatorStateInfo state =
                    animator.GetCurrentAnimatorStateInfo(0);

                if (state.fullPathHash == deathHash)
                {
                    enteredDeathState = true;

                    expectedDuration = Mathf.Max(
                        expectedDuration,
                        state.length /
                        Mathf.Max(0.01f, animator.speed)
                    );

                    if (state.normalizedTime >= 1f)
                    {
                        finished = true;
                        break;
                    }
                }
                else if (enteredDeathState)
                {
                    float elapsed =
                        Time.unscaledTime - startTime;

                    float remaining =
                        expectedDuration - elapsed;

                    if (remaining > 0f)
                    {
                        yield return new WaitForSecondsRealtime(
                            remaining
                        );
                    }

                    finished = true;
                    break;
                }

                yield return null;
            }

            if (!finished)
            {
                Debug.LogWarning(
                    "死亡アニメーションの終了を確認できませんでした。"
                );
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(1f);
        }

        if (extraWaitAfterDeathAnimation > 0f)
        {
            yield return new WaitForSecondsRealtime(
                extraWaitAfterDeathAnimation
            );
        }

        // =========================
        // リスポーン処理
        // =========================

        if (playerRespawn == null)
        {
            playerRespawn = GetComponent<PlayerRespawn>();
        }

        if (playerRespawn == null)
        {
            Debug.LogError("PlayerRespawnが付いていません！");
            yield break;
        }

        // プレイヤーを初期位置へ戻す
        playerRespawn.FinishRespawn();

        // カメラを初期状態へ戻す
        RestoreCamera();

        // Animatorを通常状態へ戻す
        ResetAnimation();

        // Rigidbodyを再び有効化
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        isDead = false;

        Debug.Log("リスポーン完了！カメラもリセットしました！");
    }

    // =========================
    // 死亡時ズームアウト
    // =========================

    private IEnumerator DeathCameraZoomOut()
    {
        float startFOV = mainCamera.fieldOfView;
        float elapsed = 0f;

        if (deathZoomDuration <= 0f)
        {
            mainCamera.fieldOfView = deathZoomOutFOV;
            cameraZoomCoroutine = null;
            yield break;
        }

        while (elapsed < deathZoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / deathZoomDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.fieldOfView = Mathf.Lerp(
                startFOV,
                deathZoomOutFOV,
                t
            );

            yield return null;
        }

        mainCamera.fieldOfView = deathZoomOutFOV;
        cameraZoomCoroutine = null;
    }

    // =========================
    // カメラを初期状態へ戻す
    // =========================

    private void RestoreCamera()
    {
        if (cameraZoomCoroutine != null)
        {
            StopCoroutine(cameraZoomCoroutine);
            cameraZoomCoroutine = null;
        }

        if (cameraMoveCoroutine != null)
        {
            StopCoroutine(cameraMoveCoroutine);
            cameraMoveCoroutine = null;
        }

        if (mainCamera != null)
        {
            mainCamera.fieldOfView = Mathf.Clamp(
                PlayerPrefs.GetFloat("FOV", 75f), 60f, 100f
            );

            if (cameraIsChild)
            {
                mainCamera.transform.localPosition =
                    originalCameraPosition;

                mainCamera.transform.localRotation =
                    originalCameraRotation;
            }
            else
            {
                mainCamera.transform.position =
                    originalCameraPosition;

                mainCamera.transform.rotation =
                    originalCameraRotation;
            }
        }

        // カメラ操作を元の状態に戻す
        if (cameraControlScript != null)
        {
            cameraControlScript.enabled =
                originalCameraControlEnabled;
        }
    }

    // =========================
    // Animatorリセット
    // =========================

    private void ResetAnimation()
    {
        if (animator == null)
            return;

        animator.enabled = true;
        animator.speed = 1f;

        animator.Rebind();
        animator.Update(0f);

        animator.SetFloat("Speed", 0f);
        animator.ResetTrigger("Death");
    }
}
