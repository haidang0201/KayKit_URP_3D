using UnityEngine;
using BehaviorTreeSystem;

public class NPCBehaviorNodes
{
    public class IsHealthCriticalCondition : Node
    {
        private int currentHealth;
        private int threshold;

        public IsHealthCriticalCondition(int current, int thresh)
        {
            currentHealth = current;
            threshold = thresh;
        }

        public override NodeState Evaluate()
        {
            return (currentHealth <= threshold) ? NodeState.Success : NodeState.Failure;
        }

        public void UpdateHealth(int health)
        {
            currentHealth = health;
        }
    }

    public class IsTargetInRangeCondition : Node
    {
        private Transform npcTransform;
        private Transform target;
        private float range;

        public IsTargetInRangeCondition(Transform npc, Transform t, float r)
        {
            npcTransform = npc;
            target = t;
            range = r;
        }

        public override NodeState Evaluate()
        {
            return (target != null && Vector3.Distance(npcTransform.position, target.position) <= range) 
                ? NodeState.Success 
                : NodeState.Failure;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class HasTargetCondition : Node
    {
        private Transform target;

        public HasTargetCondition(Transform t)
        {
            target = t;
        }

        public override NodeState Evaluate()
        {
            return (target != null) ? NodeState.Success : NodeState.Failure;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class FleeAction : Node
    {
        private Transform npcTransform;
        private Transform target;
        private float moveSpeed;
        private bool faceTarget;

        public FleeAction(Transform npc, Transform t, float speed, bool face)
        {
            npcTransform = npc;
            target = t;
            moveSpeed = speed;
            faceTarget = face;
        }

        public override NodeState Evaluate()
        {
            if (target == null)
                return NodeState.Failure;

            Vector3 fleeDirection = (npcTransform.position - target.position).normalized;
            npcTransform.position += fleeDirection * (moveSpeed * Time.deltaTime);

            if (faceTarget && fleeDirection.sqrMagnitude > 0.0001f)
            {
                fleeDirection.y = 0f;
                if (fleeDirection.sqrMagnitude > 0.0001f)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(fleeDirection.normalized, Vector3.up);
                    npcTransform.rotation = Quaternion.Slerp(npcTransform.rotation, lookRotation, Time.deltaTime * 10f);
                }
            }

            return NodeState.Running;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class MoveToTargetAction : Node
    {
        private Transform npcTransform;
        private Transform target;
        private float moveSpeed;
        private float stopDistance;
        private bool faceTarget;

        public MoveToTargetAction(Transform npc, Transform t, float speed, float stop, bool face)
        {
            npcTransform = npc;
            target = t;
            moveSpeed = speed;
            stopDistance = stop;
            faceTarget = face;
        }

        public override NodeState Evaluate()
        {
            if (target == null)
                return NodeState.Failure;

            Vector3 direction = target.position - npcTransform.position;
            float distance = direction.magnitude;

            if (distance <= stopDistance)
                return NodeState.Success;

            Vector3 moveDirection = direction.normalized;
            npcTransform.position += moveDirection * (moveSpeed * Time.deltaTime);

            if (faceTarget && direction.sqrMagnitude > 0.0001f)
            {
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    npcTransform.rotation = Quaternion.Slerp(npcTransform.rotation, lookRotation, Time.deltaTime * 10f);
                }
            }

            return NodeState.Running;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class NormalAttackAction : Node
    {
        private Transform npcTransform;
        private Transform target;
        private int damage;
        private float attackCooldown;
        private float nextAttackTime;

        public NormalAttackAction(Transform npc, Transform t, int dmg, float cooldown)
        {
            npcTransform = npc;
            target = t;
            damage = dmg;
            attackCooldown = cooldown;
            nextAttackTime = 0;
        }

        public override NodeState Evaluate()
        {
            if (target == null)
                return NodeState.Failure;

            if (Time.time >= nextAttackTime)
            {
                target.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
                nextAttackTime = Time.time + attackCooldown;
            }

            return NodeState.Success;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class PowerAttackAction : Node
    {
        private Transform npcTransform;
        private Transform target;
        private int damage;
        private float attackCooldown;
        private float nextAttackTime;

        public PowerAttackAction(Transform npc, Transform t, int dmg, float cooldown)
        {
            npcTransform = npc;
            target = t;
            damage = dmg;
            attackCooldown = cooldown;
            nextAttackTime = 0;
        }

        public override NodeState Evaluate()
        {
            if (target == null)
                return NodeState.Failure;

            if (Time.time >= nextAttackTime)
            {
                target.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
                nextAttackTime = Time.time + attackCooldown;
            }

            return NodeState.Success;
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }
    }

    public class FindTargetAction : Node
    {
        private Transform npcTransform;
        private string targetTag;
        private float detectionRange;
        private Transform foundTarget;

        public FindTargetAction(Transform npc, string tag, float range)
        {
            npcTransform = npc;
            targetTag = tag;
            detectionRange = range;
            foundTarget = null;
        }

        public override NodeState Evaluate()
        {
            if (foundTarget != null)
            {
                float distance = Vector3.Distance(npcTransform.position, foundTarget.position);
                if (distance <= detectionRange)
                    return NodeState.Success;
            }

            GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
            Transform closestTarget = null;
            float closestDistance = detectionRange;

            for (int i = 0; i < targets.Length; i++)
            {
                GameObject target = targets[i];
                if (target == null)
                    continue;

                float distance = Vector3.Distance(npcTransform.position, target.transform.position);
                if (distance > closestDistance)
                    continue;

                closestDistance = distance;
                closestTarget = target.transform;
            }

            foundTarget = closestTarget;
            return (foundTarget != null) ? NodeState.Success : NodeState.Failure;
        }

        public Transform GetFoundTarget()
        {
            return foundTarget;
        }
    }
}
