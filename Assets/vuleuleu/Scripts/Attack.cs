// Script này dùng cho Behavior Tree (đánh thường khi vào tầm)

using UnityEngine;

public class Attack : Node
{
    private TargetDetector detector;
    private float damage;
    private float range;

    private float lastTime;
    private float cooldown = 1f;

    public Attack(TargetDetector detector, float damage, float range)
    {
        this.detector = detector;
        this.damage = damage;
        this.range = range;
    }

    public override State Evaluate()
    {
        if (detector.currentTarget == null)
            return State.Failure;

        float dist = Vector3.Distance(detector.transform.position, detector.currentTarget.position);

        // chưa vào tầm → fail để đi tiếp node move
        if (dist > range)
            return State.Failure;

        if (Time.time >= lastTime + cooldown)
        {
            CharacterStats target = detector.currentTarget.GetComponent<CharacterStats>();

            if (target != null)
            {
                target.TakeDamage(damage, "ATTACK");
            }

            lastTime = Time.time;
        }

        return State.Running;
    }
}