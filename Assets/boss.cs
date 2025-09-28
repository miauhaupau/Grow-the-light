using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class BossAI_Physics : MonoBehaviour
{
    public enum BossState { Patrol, Chase, Attack }
    private BossState currentState = BossState.Patrol;

    [Header("References")]
    public Transform player;
    public VisibilityController visibility;
    [Tooltip("Child transform that holds the mesh/renderer.")]
    public Transform graphics;
    [Tooltip("Keep your mesh’s local import fix here (e.g. -90 on X).")]
    public Vector3 graphicsLocalEulerOffset = new Vector3(-90f, 0f, 0f);

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 5f;   // how fast the root yaws
    public float patrolRadius = 5f;

    [Header("Combat")]
    public float visionRange = 10f;
    public float attackRange = 2.5f;
    public float damageCooldown = 2f;
    public float radiusDamage = 0.1f;

    private Rigidbody rb;
    private Vector3 patrolTarget;
    private float lastAttackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Make sure physics won't tip the root
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        // Ensure the graphics child keeps its import offset (e.g. X = -90)
        if (graphics != null)
            graphics.localRotation = Quaternion.Euler(graphicsLocalEulerOffset);

        SetRandomPatrolPoint();
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case BossState.Patrol:
                if (distance <= visionRange) currentState = BossState.Chase;
                else Patrol();
                break;

            case BossState.Chase:
                if (distance <= attackRange) currentState = BossState.Attack;
                else if (distance > visionRange * 1.5f) currentState = BossState.Patrol;
                else ChasePlayer();
                break;

            case BossState.Attack:
                if (distance > attackRange) currentState = BossState.Chase;
                else AttackPlayer();
                break;
        }
    }

    void Patrol()
    {
        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
            SetRandomPatrolPoint();
        else
            MoveTowards(patrolTarget);
    }

    void ChasePlayer()
    {
        MoveTowards(player.position);
    }

    void AttackPlayer()
    {
        // Face the player using YAW only on the ROOT
        Vector3 flatDir = (player.position - transform.position);
        flatDir.y = 0f;
        if (flatDir.sqrMagnitude > 0.0001f)
        {
            float yaw = Mathf.Atan2(flatDir.x, flatDir.z) * Mathf.Rad2Deg;
            Quaternion targetYaw = Quaternion.Euler(0f, yaw, 0f);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetYaw, rotationSpeed * Time.fixedDeltaTime));
        }

        if (Time.time - lastAttackTime >= damageCooldown)
        {
            if (visibility != null)
            {
                visibility.radius = Mathf.Max(0f, visibility.radius - radiusDamage);
                Debug.Log("Boss attacked! Radius reduced to " + visibility.radius);
            }
            lastAttackTime = Time.time;
        }

        // Reapply graphics offset (keeps X = -90 on the CHILD, not the root)
        if (graphics != null)
            graphics.localRotation = Quaternion.Euler(graphicsLocalEulerOffset);
    }

    void MoveTowards(Vector3 target)
    {
        Vector3 dir = (target - transform.position);
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.0001f)
        {
            dir.Normalize();

            // Yaw the ROOT only
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            Quaternion targetYaw = Quaternion.Euler(0f, yaw, 0f);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetYaw, rotationSpeed * Time.fixedDeltaTime));

            // Physics movement
            Vector3 next = rb.position + dir * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(next);
        }

        // Keep the CHILD’s import offset stable
        if (graphics != null)
            graphics.localRotation = Quaternion.Euler(graphicsLocalEulerOffset);
    }

    void SetRandomPatrolPoint()
    {
        Vector2 r = Random.insideUnitCircle * patrolRadius;
        patrolTarget = new Vector3(transform.position.x + r.x, transform.position.y, transform.position.z + r.y);
    }
}
