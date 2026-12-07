using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    public float lifeTime = 15f;
    public int damageMax = 10;
    private Rigidbody rb;
    private bool hit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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

        if (collision.gameObject.TryGetComponent<Player>(out Player player))
        {
            player.AdjustHealth(Mathf.Clamp((int)rb.linearVelocity.magnitude / 5, 0, damageMax));
        }
        if (TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = false;
        }

        if (rb != null)
        {
            Destroy(rb);
        }
        transform.SetParent(collision.transform);
        gameObject.GetComponent<BoxCollider>().enabled = false;

    }
}
