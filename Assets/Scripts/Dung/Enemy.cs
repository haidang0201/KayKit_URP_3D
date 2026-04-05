using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 50;

    [Header("Attack")]
    [SerializeField] private int attackDamage = 8;
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool faceTarget = true;

    [Header("Aggro")]
    [SerializeField] private float aggroDuration = 5f;

    private int currentHealth;
    private NPC currentTarget;
    private float nextAttackTime;
    private float aggroEndTime;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (currentHealth <= 0)
            return;

        UpdateTarget();

        if (currentTarget == null)
            return;

        Vector3 targetPosition = currentTarget.transform.position;
        Vector3 direction = targetPosition - transform.position;
        float distance = direction.magnitude;

        if (faceTarget && direction.sqrMagnitude > 0.0001f)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
            }
        }

        if (distance > attackRange)
        {
            Vector3 moveDirection = (targetPosition - transform.position).normalized;
            transform.position += moveDirection * (moveSpeed * Time.deltaTime);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            AttackTarget();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        aggroEndTime = Time.time + aggroDuration;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (currentTarget == null)
            currentTarget = FindClosestNPC();
    }

    private void UpdateTarget()
    {
        if (currentTarget != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (distanceToTarget <= attackRange + 5f || Time.time <= aggroEndTime)
                return;
        }

        currentTarget = FindClosestNPC();
    }

    private NPC FindClosestNPC()
    {
        NPC[] npcs = FindObjectsByType<NPC>(FindObjectsSortMode.None);
        NPC closestNPC = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < npcs.Length; i++)
        {
            NPC npc = npcs[i];
            if (npc == null)
                continue;

            float distance = Vector3.Distance(transform.position, npc.transform.position);
            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            closestNPC = npc;
        }

        return closestNPC;
    }

    private void AttackTarget()
    {
        if (currentTarget == null)
            return;

        currentTarget.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
