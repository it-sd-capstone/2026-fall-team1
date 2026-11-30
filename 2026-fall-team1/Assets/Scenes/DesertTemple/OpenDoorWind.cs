using UnityEngine;
using System.Collections;
public class OpenDoorWind : MonoBehaviour
{
    [SerializeField] private GameObject m_Door;

    [SerializeField] private float rotationAngle = 90f;
    [SerializeField] private float rotationDuration = 5f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;

    private bool isOpening;
    private bool hasOpened;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wind"))
        {
            OpenDoor();
            Debug.Log("Wind has passed through trigger!!");
            foreach (Transform child in transform) 
            { 
                child.gameObject.SetActive(false);            
            }
        } 
    }

    public void OpenDoor()
    {
        if (!isOpening && !hasOpened && m_Door != null)
        {
            StartCoroutine(RotateDoor());
        }
    }

    private IEnumerator RotateDoor()
    {
        isOpening = true;

        Quaternion startRotation = m_Door.transform.localRotation;
        Quaternion endRotation = startRotation * Quaternion.AngleAxis(
            rotationAngle,
            rotationAxis.normalized);
        float elapsedTime = 0f;

        while (elapsedTime < rotationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / rotationDuration);
            m_Door.transform.localRotation = Quaternion.Slerp(
                startRotation,
                endRotation,
                progress);
            yield return null;
        }

        m_Door.transform.localRotation = endRotation;
        isOpening = false;
        hasOpened = true;
    }
}
