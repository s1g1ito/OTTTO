using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallChase : MonoBehaviour
{
    public Transform player;
    public float downSpeed = 3f;
    public float chaseSpeed = 5f;
    public float targetHeight = 1f;
    private Rigidbody rb;
    private bool activated, chasing, finished, configured;
    private Vector3 moveDirection, chaseStart;
    private float landingY, travelDistance;
    private Quaternion initialRotation;
    private float currentRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        initialRotation = rb.rotation;
        landingY = targetHeight;
    }

    public void Configure(Transform target, Vector3 direction, float floorY, float distance)
    {
        player = target;
        moveDirection = direction.normalized;
        landingY = floorY + targetHeight;
        travelDistance = distance;
        configured = true;
    }

    public void Activate()
    {
        if (!finished) activated = true;
    }

    private void FixedUpdate()
    {
        if (!activated || finished) return;
        if (!chasing)
        {
            Vector3 pos = rb.position;
            pos.y = Mathf.MoveTowards(pos.y, landingY, Mathf.Max(0.01f, downSpeed) * Time.fixedDeltaTime);
            rb.MovePosition(pos);
            currentRotation = Mathf.MoveTowards(currentRotation, 180f, 360f * Time.fixedDeltaTime);
            rb.MoveRotation(initialRotation * Quaternion.Euler(0, 0, currentRotation));
            if (Mathf.Abs(pos.y - landingY) > 0.001f) return;
            rb.position = pos;
            if (!configured)
            {
                if (player == null) { finished = true; return; }
                moveDirection = player.position - pos;
                moveDirection.y = 0;
                moveDirection.Normalize();
            }
            chaseStart = pos;
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            chasing = true;
            return;
        }
        float speed = Mathf.Max(0f, chaseSpeed);
        if (configured)
        {
            float remaining = travelDistance - Vector3.Dot(rb.position - chaseStart, moveDirection);
            if (remaining <= 0.02f) { StopBall(); return; }
            speed = Mathf.Min(speed, remaining / Time.fixedDeltaTime);
        }
        Vector3 velocity = rb.linearVelocity;
        velocity.x = moveDirection.x * speed;
        velocity.z = moveDirection.z * speed;
        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!chasing || finished) return;
        if (player != null && (collision.transform == player || collision.transform.IsChildOf(player)))
        {
            StopBall();
            return;
        }
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, moveDirection) < -0.5f)
            {
                StopBall();
                break;
            }
        }
    }

    private void StopBall()
    {
        finished = true;
        chasing = false;
        Vector3 velocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0, velocity.y, 0);
        rb.angularVelocity = Vector3.zero;
    }
}
