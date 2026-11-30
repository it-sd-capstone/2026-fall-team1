using System.Linq;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] public float bounceTop = 0.25f;
    [SerializeField] public float bounceSpeed = 2f;
    [SerializeField] public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);
    [SerializeField] public int itemIndex;

    private Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * bounceSpeed) * bounceTop;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        transform.Rotate(rotationSpeed * Time.deltaTime);
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponentInChildren<WeaponManager>().UnlockWeapon(itemIndex);
            gameObject.SetActive(false);
        }
    }
}
