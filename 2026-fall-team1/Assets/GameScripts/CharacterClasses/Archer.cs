using System.Collections;
using UnityEditor.VersionControl;
using UnityEngine;

public class Archer : Enemy
{
    [Header("Targeting")]
    //public Transform player;
    public float attackRange = 15f;
    public float rotationSpeed = 5f;

    [Header("Shooting")]
    public GameObject arrowPrefab;
    public Transform firePoint; // An empty child object placed at the barrel/hand
    //public float fireRate = 1.5f; // Shots per second

    public float distanceToPlayer;
    private float nextFireTime = 0f;

    void Update()
    {
        if (playerCharacter == null) return;

        distanceToPlayer = Vector3.Distance(transform.position, playerCharacter.transform.position);

        if (distanceToPlayer <= attackRange)
        {
            FacePlayer();

            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + (1f * attackDelay);
            }
        }
    }

    void FacePlayer()
    {
        Vector3 direction = (playerCharacter.transform.position - transform.position).normalized;
        // Keep the enemy upright (ignore Y-axis tilting)
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void Shoot()
    {
        // Aim the firePoint directly at the player (including height differences)
        firePoint.LookAt(playerCharacter.transform.position);

        // Spawn the projectile
        GameObject arrow = Instantiate(arrowPrefab, firePoint.position, firePoint.rotation);

        if (arrow.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(firePoint.forward * distanceToPlayer * 4, ForceMode.Impulse);
        }
    }
}

