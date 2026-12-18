using UnityEngine;
using UnityEngine.InputSystem;

// 他のスクリプトより後に実行する
[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    [Header("プレイヤー設定")]
    public PlayerMovement playerMovement;

    [Header("カメラの揺れ設定")]
    public float shakeDuration = 0.2f;
    public float shakeStrength = 0.05f;

    private float remainingTime;
    private Vector3 shakeOffset;
    private Vector3 lastPosition;

    private void Start()
    {
        if (playerMovement == null)
        {
            playerMovement =
                GetComponentInParent<PlayerMovement>();
        }
    }

    private void Update()
    {
        // Tキーで動作確認
        if (Keyboard.current != null &&
            Keyboard.current.tKey.wasPressedThisFrame)
        {
            Shake();
        }
    }

    // 外部から揺れを発生させる
    public void Shake()
    {
        // オプション設定を確認
        if (PlayerPrefs.GetInt("CameraShake", 0) == 0)
        {
            Debug.Log("カメラの揺れがOFFです");
            return;
        }

        // 死亡中は揺らさない
        if (playerMovement != null &&
            playerMovement.IsDead)
        {
            return;
        }

        remainingTime = shakeDuration;

        Debug.Log("カメラの揺れ開始！ 対象 " + gameObject.name);
    }

    private void LateUpdate()
    {
        // 死亡アニメーションを優先
        if (playerMovement != null &&
            playerMovement.IsDead)
        {
            remainingTime = 0f;
            RemoveShake();
            return;
        }

        // 前回の揺れを解除
        RemoveShake();

        // 設定がOFFの場合
        if (PlayerPrefs.GetInt("CameraShake", 0) == 0)
        {
            remainingTime = 0f;
            return;
        }

        // 一時停止中や揺れ終了後は処理しない
        if (Time.timeScale == 0f ||
            remainingTime <= 0f ||
            shakeDuration <= 0f)
        {
            return;
        }

        // 時間経過で揺れを弱くする
        float power =
            Mathf.Clamp01(remainingTime / shakeDuration);

        // 左右と上下にランダムに揺らす
        Vector2 randomOffset =
            Random.insideUnitCircle * shakeStrength * power;

        shakeOffset = new Vector3(
            randomOffset.x,
            randomOffset.y,
            0f
        );

        // カメラに揺れを反映
        transform.localPosition += shakeOffset;

        lastPosition = transform.localPosition;

        remainingTime -= Time.deltaTime;
    }

    // 自分が追加した揺れを解除
    private void RemoveShake()
    {
        if (shakeOffset != Vector3.zero &&
            transform.localPosition == lastPosition)
        {
            transform.localPosition -= shakeOffset;
        }

        shakeOffset = Vector3.zero;
    }

    private void OnDisable()
    {
        RemoveShake();
        remainingTime = 0f;
    }

    [ContextMenu("Test Shake")]
    private void TestShake()
    {
        Shake();
    }
}