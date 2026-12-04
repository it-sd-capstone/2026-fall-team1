using UnityEngine;

public class WindGust : MonoBehaviour
{
    [SerializeField] public float riseSpeed = 3f;
    [SerializeField] public float duration = 1.0f;

    void Start()
    {
        Destroy(gameObject, duration);
    }

    void Update()
    {
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Character"))
        {
            if (other.TryGetComponent<CharacterController>(out CharacterController controller))
            {
                // Moves the player upward smoothly without changing hierarchy parents
                controller.Move(Vector3.up * riseSpeed * Time.deltaTime);
            }
        }
    }
}