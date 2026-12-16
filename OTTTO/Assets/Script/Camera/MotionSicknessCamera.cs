using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MotionSicknessCamera : MonoBehaviour
{
    private Camera playerCamera;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        // •Û‘¶‚³‚ê‚½‹–ìŠp‚ğæ“¾
        float fov = PlayerPrefs.GetFloat("FOV", 75f);

        // ƒJƒƒ‰‚É‹–ìŠp‚ğ”½‰f
        playerCamera.fieldOfView = Mathf.Clamp(fov, 60f, 100f);
    }
}