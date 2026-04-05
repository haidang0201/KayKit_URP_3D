using UnityEngine;

using BehaviorTreeSystem;

public class NPC : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private string enemyTag = "Enemy";
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 1.8f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private bool faceTarget = true;

    [Header("Attack")]
    [SerializeField] private int normalAttackDamage = 10;
    [SerializeField] private int powerAttackDamage = 20;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    private Node behaviorTree;
    private NPCBehaviorNodes.FindTargetAction findTargetNode;
    private NPCBehaviorNodes.HasTargetCondition hasTargetNode;
    private NPCBehaviorNodes.IsHealthCriticalCondition isHealthCriticalNode;
    private NPCBehaviorNodes.IsHealthCriticalCondition isHealthLowNode;
    private NPCBehaviorNodes.MoveToTargetAction moveToTargetNode;
    private NPCBehaviorNodes.NormalAttackAction normalAttackNode;
    private NPCBehaviorNodes.PowerAttackAction powerAttackNode;
    private NPCBehaviorNodes.FleeAction fleeNode;

    private void OnEnable()
    {
        currentHealth = maxHealth;
        InitializeBehaviorTree();
    }

    private void InitializeBehaviorTree()
    {
        findTargetNode = new NPCBehaviorNodes.FindTargetAction(transform, enemyTag, detectionRange);
        hasTargetNode = new NPCBehaviorNodes.HasTargetCondition(null);
        isHealthCriticalNode = new NPCBehaviorNodes.IsHealthCriticalCondition(currentHealth, 50);
        isHealthLowNode = new NPCBehaviorNodes.IsHealthCriticalCondition(currentHealth, 60);
        moveToTargetNode = new NPCBehaviorNodes.MoveToTargetAction(transform, null, moveSpeed, attackRange, faceTarget);
        normalAttackNode = new NPCBehaviorNodes.NormalAttackAction(transform, null, normalAttackDamage, attackCooldown);
        powerAttackNode = new NPCBehaviorNodes.PowerAttackAction(transform, null, powerAttackDamage, attackCooldown);
        fleeNode = new NPCBehaviorNodes.FleeAction(transform, null, moveSpeed, faceTarget);

        behaviorTree = new Sequence(
            findTargetNode,
            new Selector(
                new Sequence(
                    isHealthCriticalNode,
                    fleeNode
                ),
                new Sequence(
                    isHealthLowNode,
                    new Selector(
                        new Sequence(
                            moveToTargetNode,
                            powerAttackNode
                        ),
                        powerAttackNode
                    )
                ),
                new Selector(
                    new Sequence(
                        moveToTargetNode,
                        normalAttackNode
                    ),
                    normalAttackNode
                )
            )
        );
    }

    private void Update()
    {
        UpdateBehaviorTree();
    }

    private void UpdateBehaviorTree()
    {
        isHealthCriticalNode.UpdateHealth(currentHealth);
        isHealthLowNode.UpdateHealth(currentHealth);

        Transform targetFound = findTargetNode.GetFoundTarget();
        hasTargetNode.SetTarget(targetFound);
        moveToTargetNode.SetTarget(targetFound);
        normalAttackNode.SetTarget(targetFound);
        powerAttackNode.SetTarget(targetFound);
        fleeNode.SetTarget(targetFound);

        behaviorTree.Evaluate();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
