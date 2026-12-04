using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float lifeTime = 15f;
    private Rigidbody rb;
    private bool hit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Continuous Dynamic prevents fast arrows from tunneling through thin walls/enemies
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        if (!hit && rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hit) return;
        hit = true;

        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.AdjustHealth((int)rb.linearVelocity.magnitude);
        }

        // Freeze physics and stick into whatever was hit (enemy, wall, or ground)
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.SetParent(collision.transform);
        GetComponent<BoxCollider>().enabled = false;
    }
}
