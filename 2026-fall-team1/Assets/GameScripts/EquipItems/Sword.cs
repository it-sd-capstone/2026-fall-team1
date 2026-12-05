using UnityEngine;
using UnityEngine.InputSystem;

public class Sword : MonoBehaviour
{
    [SerializeField]
    private GameObject PlayerCharacter;
    [SerializeField]
    private GameObject ItemHolder;
    [SerializeField]
    private float attackRange = 1f;
    [SerializeField]
    private Transform attackPoint;
    [SerializeField]
    private LayerMask enemyLayers;
    [SerializeField]
    private int attackDamage = 5;
    [SerializeField]
    private float attackDelay = 2f;
    [SerializeField]
    private Transform cameraTransform;
    [SerializeField]
    private Animator animator;
    //[SerializeField]
    //private Transform weaponTransform;

    private Vector2 attackInput;
    private bool attacking = false;
    private float attackTime;
    private float knockbackForce = 10f;
    private bool attackHit = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // When Sword is created, place it at the position of the ItemHolder
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 attackDirection = new Vector3(attackInput.x, 0f, attackInput.y);

        if (attackDirection.sqrMagnitude > 1f)
        {
            attackDirection.Normalize();
        }

        if (attackDirection.sqrMagnitude > 0f)
        {
            if (!attacking && attackTime <=0)
            {
                Debug.Log("Attack() called");
                Attack(attackDirection);
            }

        }

        if (attackTime > 0f)
        {
            attackTime -= Time.deltaTime;
            if (attackTime <= 0f)
            {
                attacking = false;
                attackHit = false;
            }
        }
    }

    private void OnAttack(InputValue input)
    {
        attackInput = input.Get<Vector2>();
    }

    private void Attack(Vector3 attackDirection)
    {
        // Delay Time between attacks
        attacking = true;
        attackTime = attackDelay;

        // rotate the player toward attack

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 newAttackDirection = (forward * attackDirection.z + right * attackDirection.x).normalized;


        Quaternion targetRotation = Quaternion.LookRotation(newAttackDirection, Vector3.up);
        PlayerCharacter.transform.rotation = targetRotation;
        //weaponTransform.transform.rotation = targetRotation;







        //Attack animation
        animator.SetTrigger("AttackTrigger");

        //// Detect Enemies in range
        //Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        //// Damage all Enemies 
        //foreach (Collider enemy in hitEnemies)
        //{
        //    Debug.Log("enemy hit");
        //    if (enemy.GetComponent<Enemy>()) 
        //    {
        //        Debug.Log("damage enemy");
        //        enemy.GetComponent<Enemy>().AdjustHealth(attackDamage);
        //    } else
        //    {
        //        Debug.Log(enemy.name + " Not registering as an enemy");
        //    }

        //}
    }

    public void onContactEnter(Collider enemyCollider)
    {
        if (enemyCollider.GetComponent<Enemy>() && attacking && !attackHit)
        {
            Debug.Log("Enemy Hit");
            attackHit = true;
            // Damage Enemy
            enemyCollider.GetComponent<Enemy>().AdjustHealth(attackDamage);

            // Knockback Enemy if possible
            Rigidbody rbEnemy = enemyCollider.GetComponent<Rigidbody>();
            if (rbEnemy != null)
            {
                Vector3 direction = (rbEnemy.transform.position - PlayerCharacter.transform.position).normalized;
                direction.y = 0.1f;

                rbEnemy.linearVelocity = Vector3.zero;
                rbEnemy.AddForce(direction * knockbackForce, ForceMode.Impulse);
            }
        }

    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
