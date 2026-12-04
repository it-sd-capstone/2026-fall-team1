using UnityEngine;

public class BossDoor : MonoBehaviour
{
    [Header("Boss Reference")]
    public GameObject boss;

    [Header("Door Movement")]
    public Vector3 openOffset = new Vector3(0f, 4f, 0f);
    public float openSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;
    }

    void Update()
    {
        // Checks if the boss was destroyed (boss == null) OR disabled (!boss.activeInHierarchy)
        if (!isOpen && (boss == null || !boss.activeInHierarchy))
        {
            isOpen = true;
        }

        // Smoothly slide the door open
        if (isOpen)
        {
            transform.position = Vector3.Lerp(transform.position, openPosition, Time.deltaTime * openSpeed);
        }
    }
}