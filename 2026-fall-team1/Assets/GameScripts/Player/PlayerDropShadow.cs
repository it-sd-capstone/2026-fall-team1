using UnityEngine;

public class PlayerDropShadow : MonoBehaviour
{
    [SerializeField] private Transform shadowTransform;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float baseScale = 1.2f;

    void LateUpdate()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, maxDistance, groundLayer))
        {
            shadowTransform.gameObject.SetActive(true);
            shadowTransform.position = hit.point + hit.normal * 0.02f;
            //shadowTransform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            float heightFactor = 1f - (hit.distance / maxDistance);
            shadowTransform.localScale = Vector3.one * (baseScale * Mathf.Clamp(heightFactor, 0.3f, 1f));
        }
        else
        {
            shadowTransform.gameObject.SetActive(false);
        }
    }
}
