using UnityEngine;
using UnityEngine.InputSystem;

public class DashStaff : MonoBehaviour
{
    [SerializeField]
    private GameObject player;
    [SerializeField]
    private Transform cameraTransform;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private float dashDuration;
    [SerializeField]
    private float dashSpeed;
    private Vector2 attackInput;
    private bool dashing;
    private float dashDelay;
    private Vector3 dashVelocity;
    private CharacterController controller;
    private float groundedSlopeForce = -2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        dashing = false;   
        dashDelay = 0f;
        dashVelocity = Vector3.zero;
        controller = player.GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 attackDirection = new Vector3(attackInput.x, 0f, attackInput.y);
        if (attackDirection.sqrMagnitude > 1f) { attackDirection.Normalize(); }

        if (attackDirection.sqrMagnitude > 0f )
        {
            if (!dashing && dashDelay <= 0)
            {
                Dash(attackDirection);
            }
        }

        if (dashDelay > 0f)
        {
            DashTimerUpdate();
        }

        if (dashVelocity.magnitude > 0f)
        {
            controller.Move(dashVelocity * Time.deltaTime);
        }

        dashVelocity = Vector3.Lerp(dashVelocity, Vector3.zero, dashDuration * Time.deltaTime);

    }

    private void OnAttack(InputValue input)
    {
        attackInput = input.Get<Vector2>();
    }

    private void Dash(Vector3 attackDirection) 
    {
        // Delay time between dashes
        dashing = true;
        dashDelay = dashDuration;

        // Rotate player towards dash
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 newDashDirection = (forward * attackDirection.z + right * attackDirection.x).normalized;
        Vector3 gravityForce = new Vector3(0f, groundedSlopeForce, 0f);

        Quaternion targetRotation = Quaternion.LookRotation(newDashDirection, Vector3.up);
        player.transform.rotation = targetRotation;

        // Play the attack animation
        animator.SetTrigger("AttackTrigger");

        // Apply the burst of speed
        dashVelocity = newDashDirection * dashSpeed + gravityForce;


    }

    private void DashTimerUpdate()
    {
        dashDelay -= Time.deltaTime;
        if (dashDelay <= 0f)
        {
            dashing = false;
        }
    }
}
