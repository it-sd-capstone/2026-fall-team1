using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float lifeTime = 15f;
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

        if (collision.gameObject.GetComponent<Enemy>())
        {
            collision.gameObject.GetComponent<Enemy>().AdjustHealth((int)rb.linearVelocity.magnitude);
        } 
        if (collision.gameObject.GetComponent<Player>())
        {
            collision.gameObject.GetComponent<Player>().AdjustHealth((int)rb.linearVelocity.magnitude);
        }
        rb.isKinematic = true;
        transform.SetParent(collision.transform);
        gameObject.GetComponent<BoxCollider>().enabled = false;

    }
}
