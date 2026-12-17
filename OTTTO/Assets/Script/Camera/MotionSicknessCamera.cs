using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MotionSicknessCamera : MonoBehaviour
{
    private Camera playerCamera;

    [Header("死亡時の視野角")]
    public float deathFOV = 85f;

    // 死亡演出中かどうか
    private bool isDead = false;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        // 死亡アニメーション中
        if (isDead)
        {
            playerCamera.fieldOfView = deathFOV;
            return;
        }

        // 保存された視野角を取得
        float fov = PlayerPrefs.GetFloat("FOV", 75f);

        // 通常時の視野角を反映
        playerCamera.fieldOfView =
            Mathf.Clamp(fov, 60f, 100f);
    }

    // 死亡アニメーション開始
    public void StartDeathCamera()
    {
        isDead = true;
    }

    // リスポーン時
    public void EndDeathCamera()
    {
        isDead = false;
    }
}