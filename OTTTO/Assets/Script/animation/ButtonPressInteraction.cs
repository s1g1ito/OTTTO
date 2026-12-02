
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonPressInteraction : MonoBehaviour
{
    public Transform buttonTarget;
    public float buttonDistance = 2f;

    private Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animatorが見つかりません！");
        }
        else
        {
            Debug.Log("Animator取得成功！");
        }
    }

    void Update()
    {
        // Eキー入力確認
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Eキーが押されました！");

            if (buttonTarget == null)
            {
                Debug.LogError("Button Targetが設定されていません！");
                return;
            }

            // 距離を計算
            float distance = Vector3.Distance(
                transform.position,
                buttonTarget.position
            );

            Debug.Log("ボタンまでの距離：" + distance);

            if (distance <= buttonDistance)
            {
                Debug.Log("ボタンの範囲内です！");

                if (animator != null)
                {
                    animator.SetTrigger("PressButton");
                    Debug.Log("アニメーション再生！");
                }
            }
            else
            {
                Debug.Log("ボタンから離れています！");
            }
        }
    }
}
