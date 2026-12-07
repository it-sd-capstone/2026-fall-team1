using System;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class Player : Character
{
    private int lives;
    private int coins;
    [SerializeField]
    private float jumpForce = 5;
    [SerializeField] public float playerTurnSpeed = 120f;

    //private Vector2 moveVector;
    private Vector2 moveInput;
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController controller;
    [SerializeField]
    private GameObject ItemHolder;
    [SerializeField] private Animator animator;
    [SerializeField] public Transform spawnPoint;
    [SerializeField] private SaveManager saveManager;

    private WeaponManager weaponManager;

    private float groundedSlopeForce = -2f;
    private Vector3 playerVelocity;
    private float moveMagnituede;

    // Need to add arrays for unlocked items and equiped items after EquipItem is completed

    protected override void Awake()
    {
        base.Awake();
        if (spawnPoint == null)
        {
            GameObject defaultSpawn = new GameObject("DefaultSpawnPoint");
            defaultSpawn.transform.SetPositionAndRotation(transform.position, transform.rotation);
            spawnPoint = defaultSpawn.transform;
        }
        if (cameraTransform == null)
        { cameraTransform = Camera.main.transform; }
        if (controller == null)
        { controller = GetComponent<CharacterController>(); }
        if (saveManager == null)
        { saveManager = FindAnyObjectByType<SaveManager>(); }

        weaponManager = ItemHolder.GetComponent<WeaponManager>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) { return; }
        if (controller.isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = groundedSlopeForce;
        } else
        {
            playerVelocity.y += Physics.gravity.y * Time.deltaTime;
        }

        Vector3 inputDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        if (inputDirection.sqrMagnitude > 1f)
        {
            inputDirection.Normalize();
        }

        moveMagnituede = inputDirection.magnitude;

        if (inputDirection.sqrMagnitude > 0f)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

            camForward.y = 0f;
            camRight.y = 0f;

            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = (camForward * inputDirection.z) + (camRight * inputDirection.x);
            playerVelocity.x = moveDirection.x * speed;
            playerVelocity.z = moveDirection.z * speed;

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    playerTurnSpeed * Time.deltaTime
                    );
            }
        } else
        {
            playerVelocity.x = 0f;
            playerVelocity.z = 0f;
        }

            controller.Move(playerVelocity * Time.deltaTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", moveInput.magnitude);
            // add in if we use sprint like the animator
            // animator.SetBool("Sprint", sprinting);
            animator.SetBool("Grounded", controller.isGrounded);
            animator.SetFloat("VerticalSpeed", playerVelocity.y);
        }

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump()
    {
        Debug.Log("OnJump called");
        if (controller.isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y);
        }
    }

    public void OnEquip1()
    {
        weaponManager.EquipSlot(0);
    }
    public void OnEquip2()
    {
        weaponManager.EquipSlot(1);
    }
    public void OnEquip3()
    {
        weaponManager.EquipSlot(2);
    }
    public void OnEquip4()
    {
        weaponManager.EquipSlot(3);
    }

    public void DoubleJump() { }

    public void OnCameraFocus()
    {
        cameraTransform.GetComponent<CinemachineOrbitalFollow>().HorizontalAxis.Value = transform.eulerAngles.y;
    }

    public new void Die()
    {
        //Throw in some death animations here when we can
        Respawn();
    }

    public void Respawn()
    {
        // Reset momentum so gravity doesn't carry over into the respawn
        playerVelocity = Vector3.zero;

        // If a checkpoint/save file exists, load position and saved stats from SaveManager
        if (saveManager != null && saveManager.HasSaveFile())
        {
            saveManager.LoadGame();

            // Ensure health is restored above 0 in case the player saved at zero health
            if (CurrentHealth <= 0)
            {
                CurrentHealth = maxHealth;
            }
        }
        else
        {
            // Fallback to default spawnPoint if the player dies before hitting any checkpoint
            CurrentHealth = maxHealth;

            if (spawnPoint != null)
            {
                if (controller != null) { controller.enabled = false; }
                transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
                if (controller != null) { controller.enabled = true; }
            }
        }
    }

    public void CheckCoins() { }

    // added public constructors for save access
    public int Lives { get { return lives; } set { lives = value; } }
    public int Coins { get { return coins; } set { coins = value; } }
}
