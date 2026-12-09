using UnityEngine;

public class BallGimmickTrigger : MonoBehaviour
{
    private BallChase ball;
    private Transform player;
    private bool triggered;

    public void Initialize(BallChase target, Transform playerTransform)
    {
        ball = target;
        player = playerTransform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || ball == null || player == null) return;
        if (other.transform != player && !other.transform.IsChildOf(player)) return;
        triggered = true;
        ball.Activate();
    }
}