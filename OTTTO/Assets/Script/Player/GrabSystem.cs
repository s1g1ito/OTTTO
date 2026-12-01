
using UnityEngine;
using UnityEngine.InputSystem;

public class GrabSystem : MonoBehaviour
{
    // ==============================
    // 掴む設定
    // ==============================

    [Header("掴む設定")]

    public float grabDistance = 3f;

    public Camera playerCamera;

    public Transform holdPoint;


    // ==============================
    // 落下・死亡時の設定
    // ==============================

    [Header("落下・死亡時の保持解除")]

    [Tooltip("この高さより下に落ちると箱を自動で離す")]
    public float releaseFallHeight = -4f;


    // ==============================
    // 現在の状態
    // ==============================

    private GameObject heldObject;

    private Animator animator;

    private Collider playerCollider;

    private Collider[] heldObjectColliders;

    private PlayerMovement playerMovement;


    // ==============================
    // Start
    // ==============================

    private void Start()
    {
        animator =
            GetComponentInChildren<Animator>(true);

        playerCollider =
            GetComponent<Collider>();

        playerMovement =
            GetComponent<PlayerMovement>();

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }


    // ==============================
    // Update
    // ==============================

    private void Update()
    {
        // プレイヤーが死亡中か確認
        bool isDead =
            playerMovement != null &&
            playerMovement.IsDead;

        // プレイヤーが落下中か確認
        bool isFalling =
            transform.position.y < releaseFallHeight;


        // ==============================
        // 死亡・落下時の処理
        // ==============================

        if (isDead || isFalling)
        {
            // 箱を持っていれば強制的に離す
            if (heldObject != null)
            {
                Debug.Log(
                    "【GrabSystem】死亡・落下を検知。" +
                    "箱を自動で手放します"
                );

                DropObject();
            }

            // 死亡中・落下中は掴めない
            return;
        }


        // ==============================
        // 通常のEキー操作
        // ==============================

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldObject == null)
            {
                TryGrab();
            }
            else
            {
                DropObject();
            }
        }
    }


    // ==============================
    // 箱を探す
    // ==============================

    private void TryGrab()
    {
        if (playerCamera == null ||
            holdPoint == null)
        {
            Debug.LogError(
                "【GrabSystem】Player Cameraまたは" +
                "Hold Pointが未設定です"
            );

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            grabDistance))
        {
            if (hit.collider.CompareTag("KeyBox"))
            {
                GrabObject(
                    hit.collider.gameObject
                );
            }
            else
            {
                Debug.Log(
                    "これはKeyBoxではありません"
                );
            }
        }
    }


    // ==============================
    // 箱を掴む
    // ==============================

    private void GrabObject(GameObject obj)
    {
        if (obj == null || holdPoint == null)
        {
            return;
        }

        heldObject = obj;


        // 箱をHoldPointの位置へ移動
        heldObject.transform.position =
            holdPoint.position;


        // プレイヤーの子オブジェクトにする
        heldObject.transform.SetParent(
            holdPoint,
            true
        );


        // ==============================
        // Rigidbodyを停止
        // ==============================

        Rigidbody rb =
            heldObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            rb.isKinematic = true;
        }


        // ==============================
        // プレイヤーとの衝突を無効化
        // ==============================

        heldObjectColliders =
            heldObject.GetComponentsInChildren<Collider>();

        foreach (Collider boxCollider
                 in heldObjectColliders)
        {
            if (playerCollider != null &&
                boxCollider != null)
            {
                Physics.IgnoreCollision(
                    playerCollider,
                    boxCollider,
                    true
                );
            }
        }


        // ==============================
        // Animator切り替え
        // ==============================

        if (animator != null)
        {
            animator.SetBool(
                "IsHolding",
                true
            );
        }

        Debug.Log("KeyBoxを掴みました！");
    }


    // ==============================
    // 箱を離す
    // 通常操作でも死亡時でも使用する
    // ==============================

    public void DropObject()
    {
        // 箱を持っていない場合
        if (heldObject == null)
        {
            if (animator != null)
            {
                animator.SetBool(
                    "IsHolding",
                    false
                );
            }

            return;
        }


        // ==============================
        // 親子関係を解除
        // ==============================

        // これで箱はプレイヤーから独立する
        heldObject.transform.SetParent(
            null,
            true
        );


        // ==============================
        // プレイヤーとの衝突を元に戻す
        // ==============================

        if (heldObjectColliders != null)
        {
            foreach (Collider boxCollider
                     in heldObjectColliders)
            {
                if (playerCollider != null &&
                    boxCollider != null)
                {
                    Physics.IgnoreCollision(
                        playerCollider,
                        boxCollider,
                        false
                    );
                }
            }
        }


        // ==============================
        // Rigidbodyを再開
        // ==============================

        Rigidbody rb =
            heldObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }


        // ==============================
        // Animator切り替え
        // ==============================

        if (animator != null)
        {
            animator.SetBool(
                "IsHolding",
                false
            );
        }


        // ==============================
        // 保持情報をリセット
        // ==============================

        heldObject = null;
        heldObjectColliders = null;

        Debug.Log(
            "【GrabSystem】KeyBoxを離しました！"
        );
    }


    // ==============================
    // スクリプト無効化時
    // ==============================

    private void OnDisable()
    {
        // スクリプトが無効化された場合も
        // 箱を保持したままにしない
        if (heldObject != null)
        {
            DropObject();
        }
    }
}
