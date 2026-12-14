using UnityEngine;

public class CodeWatchTrigger : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Player‚ÌƒJƒƒ‰")]
    public Camera playerCamera;

    [Header("Code‚ğŒ©‚é‹——£")]
    public float watchDistance = 5f;

    [Header("•K—v‚È‹”FŠÔ")]
    public float requiredWatchTime = 3f;

    [Header("’ÇÕ‚·‚éEnemyHunter")]
    public EnemyHunter hunter;

    [Header("‹ŠE‚ğÕ‚éWall")]
    public LayerMask wallMask;

    [Header("Code”»’è")]
    public Collider codeCollider;

    [Header("ÀÛ‚É•\¦‚³‚ê‚Ä‚¢‚éCode")]
    public Transform codeTarget;

    [Header("SlowPlate")]
    public GameObject[] slowPlates;

    [Header("SlowPlate”z’uİ’è")]
    public float slowPlateMinDistanceFromPlayer = 5f;

    public float slowPlateMinDistance = 2f;

    public float codeSceneTriggerDistance = 3f;

    public int slowPlateMaxTryCount = 100;

    private float watchTimer = 0f;
    private bool triggered = false;
    private bool wasWatching = false;


    void Start()
    {
        // ==========================================
        // Playeræ“¾
        // ==========================================

        if (player == null)
        {
            GameObject obj =
                GameObject.FindGameObjectWithTag("Player");

            if (obj != null)
            {
                player = obj.transform;

                Debug.Log(
                    "yCodeWatchzPlayer‚ğæ“¾‚µ‚Ü‚µ‚½"
                );
            }
            else
            {
                Debug.LogError(
                    "yCodeWatchzPlayerƒ^ƒO‚ÌƒIƒuƒWƒFƒNƒg‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
                );
            }
        }


        // ==========================================
        // Cameraæ“¾
        // ==========================================

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera != null)
        {
            Debug.Log(
                "yCodeWatchzPlayerƒJƒƒ‰‚ğæ“¾‚µ‚Ü‚µ‚½F" +
                playerCamera.name
            );
        }
        else
        {
            Debug.LogError(
                "yCodeWatchzMain Camera‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );
        }


        // ==========================================
        // EnemyHunteræ“¾
        // ==========================================

        if (hunter == null)
        {
            hunter =
                Object.FindAnyObjectByType<EnemyHunter>();
        }

        if (hunter != null)
        {
            Debug.Log(
                "yCodeWatchzEnemyHunter‚ğæ“¾‚µ‚Ü‚µ‚½F" +
                hunter.name
            );
        }
        else
        {
            Debug.LogError(
                "yCodeWatchzEnemyHunter‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );
        }

        // ==========================================
        // Codeæ“¾
        // ==========================================

        if (codeTarget == null)
        {
            Transform parent = transform.parent;

            if (parent != null)
            {
                codeTarget = parent.Find("Code");
            }
        }

        if (codeTarget != null)
        {
            Debug.Log(
                "yCodeWatchzCode‚ğæ“¾‚µ‚Ü‚µ‚½F" +
                codeTarget.name
            );
        }
        else
        {
            Debug.LogError(
                "yCodeWatchzCode‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );
        }

        // ==========================================
        // SlowPlate‚ğÅ‰‚Í”ñ•\¦
        // ==========================================

        foreach (GameObject plate in slowPlates)
        {
            if (plate != null)
            {
                plate.SetActive(false);
            }
        }
    }


    void Update()
    {
        if (triggered)
            return;

        if (player == null)
            return;

        if (playerCamera == null)
            return;


        bool isWatching =
            IsPlayerWatchingCode();


        // ==========================================
        // Code‚ğŒ©‚Ä‚¢‚é
        // ==========================================

        if (isWatching)
        {
            watchTimer += Time.deltaTime;


            if (!wasWatching)
            {
                Debug.Log(
                    "yCodeWatchzPlayer‚ªCode‚ğŒ©n‚ß‚Ü‚µ‚½"
                );

                Debug.Log(
                    "yCodeWatchzˆÃØ”Ô†F" +
                    CodeGenerator.GeneratedCode
                );
            }

            wasWatching = true;


            // 0.5•b‚²‚Æ‚É•\¦
            if (
                Mathf.FloorToInt(watchTimer * 2f) !=
                Mathf.FloorToInt(
                    (watchTimer - Time.deltaTime) * 2f
                )
            )
            {
                Debug.Log(
                    "yCodeWatchz‹”FŠÔ " +
                    watchTimer.ToString("F1") +
                    " / " +
                    requiredWatchTime.ToString("F1") +
                    "•b"
                );
            }


            // ======================================
            // 3•b’B¬
            // ======================================

            if (watchTimer >= requiredWatchTime)
            {
                ForceHunterChase();
            }
        }


        // ==========================================
        // Code‚ğŒ©‚Ä‚¢‚È‚¢
        // ==========================================

        else
        {
            if (wasWatching)
            {
                Debug.Log(
                    "yCodeWatchzPlayer‚ªCode‚©‚ç‹ü‚ğŠO‚µ‚Ü‚µ‚½"
                );

                Debug.Log(
                    "yCodeWatchz‹”Fƒ^ƒCƒ}[‚ğƒŠƒZƒbƒg‚µ‚Ü‚·"
                );
            }

            watchTimer = 0f;
            wasWatching = false;
        }
    }


    // ==================================================
    // Player‚ªCode‚ğŒ©‚Ä‚¢‚é‚©
    // ==================================================

    bool IsPlayerWatchingCode()
    {
        // ==========================================
        // Code‚ªæ“¾‚Å‚«‚Ä‚¢‚é‚©
        // ==========================================

        if (codeTarget == null)
        {
            Debug.LogWarning(
                "yCodeWatchzCodeTarget‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ"
            );

            return false;
        }

        // ==========================================
        // PlayerƒJƒƒ‰‚©‚çCode‚Ö‚Ì•ûŒü
        // ==========================================

        Vector3 directionToCode =
            codeTarget.position -
            playerCamera.transform.position;

        float distance =
            directionToCode.magnitude;

        Debug.Log(
            "yCodeWatchzCode‚Ü‚Å‚Ì‹——£F" +
            distance.ToString("F2")
        );

        // ==========================================
        // ‹——£ƒ`ƒFƒbƒN
        // ==========================================

        if (distance > watchDistance)
        {
            Debug.Log(
                "yCodeWatchzCode‚ª‰“‚·‚¬‚Ü‚·"
            );

            return false;
        }

        // ==========================================
        // Code‚ªƒJƒƒ‰‚Ì³–Ê‚É‚ ‚é‚©
        // ==========================================

        Vector3 direction =
            directionToCode.normalized;

        float angle =
            Vector3.Angle(
                playerCamera.transform.forward,
                direction
            );

        Debug.Log(
            "yCodeWatchzCode‚Æ‚ÌŠp“xF" +
            angle.ToString("F2") +
            "“x"
        );

        // ‰æ–Ê’†‰›‚©‚ç‘å‚«‚­ŠO‚ê‚Ä‚¢‚é
        if (angle > 15f)
        {
            Debug.Log(
                "yCodeWatchzCode‚ª‰æ–Ê’†‰›‚©‚çŠO‚ê‚Ä‚¢‚Ü‚·"
            );

            return false;
        }

        // ==========================================
        // Code‚Ü‚Å‚ÌŠÔ‚ÉWall‚ª‚ ‚é‚©Šm”F
        // ==========================================

        Debug.DrawRay(
            playerCamera.transform.position,
            direction * distance,
            Color.cyan
        );

        RaycastHit wallHit;

        if (Physics.Raycast(
            playerCamera.transform.position,
            direction,
            out wallHit,
            distance,
            wallMask
        ))
        {
            Debug.Log(
                "yCodeWatchzCode‚Ìè‘O‚ÉWall‚ª‚ ‚è‚Ü‚·F" +
                wallHit.collider.gameObject.name
            );

            return false;
        }

        // ==========================================
        // Code‚ğŒ©‚Ä‚¢‚é
        // ==========================================

        Debug.Log(
            "yCodeWatchzCode‚ğŒ©‚Ä‚¢‚Ü‚·I"
        );

        return true;
    }


    // ==================================================
    // 3•bŒ©‚½
    // ==================================================

    void ForceHunterChase()
    {
        triggered = true;


        Debug.Log(
            "================================"
        );

        Debug.Log(
            "yCodeWatchz3•b’B¬"
        );

        Debug.Log(
            "yCodeWatchzˆÃØ”Ô†F" +
            CodeGenerator.GeneratedCode
        );

        Debug.Log(
            "yCodeWatchzEnemyHunter‚Ö‹­§’ÇÕ’Ê’mI"
        );


        if (hunter == null)
        {
            Debug.LogError(
                "yCodeWatchzEnemyHunter‚ªNULL‚Å‚·I"
            );

            return;
        }


        Debug.Log(
            "yCodeWatchz’Ê’mæF" +
            hunter.name
        );


        // ==========================================
        // EnemyHunter‚Ö’Ê’m
        // ==========================================

        hunter.StartChase();


        // ==========================================
        // SlowPlate‚ğƒ‰ƒ“ƒ_ƒ€”z’u‚µ‚ÄoŒ»‚³‚¹‚é
        // ==========================================

        PlaceSlowPlates();

        foreach (GameObject plate in slowPlates)
        {
            if (plate != null)
            {
                plate.SetActive(true);

                Debug.Log(
                    "yCodeWatchzSlowPlate‚ğoŒ»‚³‚¹‚Ü‚µ‚½F" +
                    plate.name +
                    " / À•WF" +
                    plate.transform.position
                );
            }
        }


        Debug.Log(
            "yCodeWatchzStartChase()‚ğŒÄ‚Ño‚µ‚Ü‚µ‚½I"
        );
    }

    // ==================================================
    // SlowPlate‚ğ”z’u‚·‚é
    // ==================================================

    void PlaceSlowPlates()
    {
        if (slowPlates == null || slowPlates.Length == 0)
        {
            Debug.LogWarning(
                "yCodeWatchzSlowPlate‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ"
            );

            return;
        }

        // ------------------------------------------
        // GroundƒŒƒCƒ„[‚ğæ“¾
        // ------------------------------------------

        int groundLayer =
            LayerMask.NameToLayer("Ground");

        int wallLayer =
            LayerMask.NameToLayer("Wall");

        if (groundLayer == -1)
        {
            Debug.LogError(
                "yCodeWatchzGroundƒŒƒCƒ„[‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );

            return;
        }

        if (wallLayer == -1)
        {
            Debug.LogError(
                "yCodeWatchzWallƒŒƒCƒ„[‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );

            return;
        }

        int groundMask =
            1 << groundLayer;

        int wallMaskOnly =
            1 << wallLayer;


        // ------------------------------------------
        // –À˜H‚ÌGround‘S‘Ì‚Ì”ÍˆÍ‚ğæ“¾
        // ------------------------------------------

        Collider[] groundColliders =
            FindObjectsByType<Collider>(
                FindObjectsSortMode.None
            );

        Bounds mazeBounds = new Bounds();
        bool foundGround = false;

        foreach (Collider col in groundColliders)
        {
            if (col.gameObject.layer != groundLayer)
            {
                continue;
            }

            if (!foundGround)
            {
                mazeBounds = col.bounds;
                foundGround = true;
            }
            else
            {
                mazeBounds.Encapsulate(col.bounds);
            }
        }

        if (!foundGround)
        {
            Debug.LogError(
                "yCodeWatchz–À˜H‚ÌGround‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI"
            );

            return;
        }


        Debug.Log(
            "yCodeWatchzSlowPlate”z’u”ÍˆÍF" +
            mazeBounds
        );


        // ------------------------------------------
        // CodeSceneTrigger‚ğ’T‚·
        // ------------------------------------------

        CodeSceneTrigger codeSceneTrigger =
            FindAnyObjectByType<CodeSceneTrigger>();

        if (codeSceneTrigger == null)
        {
            Debug.LogWarning(
                "yCodeWatchzCodeSceneTrigger‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ"
            );
        }


        // ------------------------------------------
        // SlowPlate‚ğ1ŒÂ‚¸‚Â”z’u
        // ------------------------------------------

        for (int i = 0; i < slowPlates.Length; i++)
        {
            GameObject plate = slowPlates[i];

            if (plate == null)
            {
                continue;
            }

            bool placed = false;

            for (
                int attempt = 0;
                attempt < slowPlateMaxTryCount;
                attempt++
            )
            {
                Vector3 randomPosition;

                // --------------------------------------
                // 4ŒÂ–Ú‚Å‚Í‚È‚­u1ŒÂ–Úv‚ğ
                // CodeSceneTrigger•t‹ß‚É‚·‚é
                // --------------------------------------

                if (
                    i == 0 &&
                    codeSceneTrigger != null
                )
                {
                    Vector2 randomCircle =
                        Random.insideUnitCircle *
                        codeSceneTriggerDistance;

                    randomPosition =
                        codeSceneTrigger.transform.position;

                    randomPosition.x +=
                        randomCircle.x;

                    randomPosition.z +=
                        randomCircle.y;
                }
                else
                {
                    // ----------------------------------
                    // –À˜H‘S‘Ì‚©‚çƒ‰ƒ“ƒ_ƒ€
                    // ----------------------------------

                    randomPosition =
                        new Vector3(
                            Random.Range(
                                mazeBounds.min.x,
                                mazeBounds.max.x
                            ),
                            mazeBounds.max.y + 5f,
                            Random.Range(
                                mazeBounds.min.z,
                                mazeBounds.max.z
                            )
                        );
                }


                // --------------------------------------
                // ã‚©‚çGround‚ÖRay‚ğ”ò‚Î‚·
                // --------------------------------------

                Ray ray =
                    new Ray(
                        new Vector3(
                            randomPosition.x,
                            mazeBounds.max.y + 10f,
                            randomPosition.z
                        ),
                        Vector3.down
                    );

                RaycastHit groundHit;

                if (!Physics.Raycast(
                    ray,
                    out groundHit,
                    100f,
                    groundMask
                ))
                {
                    continue;
                }


                Vector3 finalPosition =
                    groundHit.point;

                // SlowPlate‚Ì‚‚³
                finalPosition.y += 0.02f;


                // --------------------------------------
                // Player‚Ì‹ß‚­‚È‚ç‚â‚è’¼‚·
                // --------------------------------------

                if (player != null)
                {
                    float playerDistance =
                        Vector3.Distance(
                            finalPosition,
                            player.position
                        );

                    if (
                        playerDistance <
                        slowPlateMinDistanceFromPlayer
                    )
                    {
                        continue;
                    }
                }


                // --------------------------------------
                // CodeSceneTrigger—pPlate
                // --------------------------------------

                if (
                    i == 0 &&
                    codeSceneTrigger != null
                )
                {
                    float triggerDistance =
                        Vector3.Distance(
                            finalPosition,
                            codeSceneTrigger.transform.position
                        );

                    if (
                        triggerDistance >
                        codeSceneTriggerDistance
                    )
                    {
                        continue;
                    }
                }


                // --------------------------------------
                // •Ç‚Ì’†‚É“ü‚Á‚Ä‚¢‚È‚¢‚©Šm”F
                // --------------------------------------

                Vector3 checkHalfExtents =
                    new Vector3(
                        0.4f,
                        0.1f,
                        0.4f
                    );

                bool hitWall =
                    Physics.CheckBox(
                        finalPosition,
                        checkHalfExtents,
                        Quaternion.identity,
                        wallMaskOnly
                    );

                if (hitWall)
                {
                    Debug.Log(
                        "yCodeWatchz•Ç‚Ì’†‚È‚Ì‚ÅÄ’Š‘I"
                    );

                    continue;
                }


                // --------------------------------------
                // ‘¼‚ÌSlowPlate‚Æ‹ß‚·‚¬‚È‚¢‚©
                // --------------------------------------

                bool tooClose =
                    false;

                for (int j = 0; j < i; j++)
                {
                    if (slowPlates[j] == null)
                    {
                        continue;
                    }

                    float distance =
                        Vector3.Distance(
                            finalPosition,
                            slowPlates[j].transform.position
                        );

                    if (
                        distance <
                        slowPlateMinDistance
                    )
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (tooClose)
                {
                    continue;
                }


                // --------------------------------------
                // ”z’u¬Œ÷
                // --------------------------------------

                plate.transform.position =
                    finalPosition;

                placed = true;

                Debug.Log(
                    "yCodeWatchzSlowPlate‚ğƒ‰ƒ“ƒ_ƒ€”z’uF" +
                    plate.name +
                    " ¨ " +
                    finalPosition
                );

                break;
            }


            // ------------------------------------------
            // ”z’u‚Å‚«‚È‚©‚Á‚½
            // ------------------------------------------

            if (!placed)
            {
                Debug.LogWarning(
                    "yCodeWatchzSlowPlate‚ğ”z’u‚Å‚«‚Ü‚¹‚ñ‚Å‚µ‚½F" +
                    plate.name
                );
            }
        }
    }
}