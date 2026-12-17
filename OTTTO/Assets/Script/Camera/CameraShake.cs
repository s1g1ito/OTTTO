using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("プレイヤー設定")]
    public PlayerMovement playerMovement;

    [Header("カメラの揺れ設定")]
    public float shakeDuration = 0.2f;
    public float shakeStrength = 0.05f;

    private float remainingTime;
    private Vector3 shakeOffset;

    private void Start()
    {
        if (playerMovement == null)
        {
            playerMovement =
                GetComponentInParent<PlayerMovement>();
        }
    }

    // 外部からカメラを揺らす
    public void Shake()
    {
        if (PlayerPrefs.GetInt("CameraShake", 0) == 0)
            return;

        if (playerMovement != null &&
            playerMovement.IsDead)
            return;

        remainingTime = shakeDuration;
    }

    private void LateUpdate()
    {
        // 死亡中は既存のカメラ演出を優先
        if (playerMovement != null &&
            playerMovement.IsDead)
        {
            remainingTime = 0f;
            shakeOffset = Vector3.zero;
            return;
        }

        // 前フレームの揺れを取り除く
        transform.localPosition -= shakeOffset;
        shakeOffset = Vector3.zero;

        // 設定がOFFなら揺らさない
        if (PlayerPrefs.GetInt("CameraShake", 0) == 0)
        {
            remainingTime = 0f;
            return;
        }

        if (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;

            shakeOffset =
                Random.insideUnitSphere * shakeStrength;

            transform.localPosition += shakeOffset;
        }
    }

    // 動作確認用
    [ContextMenu("Test Shake")]
    private void TestShake()
    {
        Shake();
    }
}