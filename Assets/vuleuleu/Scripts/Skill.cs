// Script này dùng cho Behavior Tree (skill damage cao hơn)

using UnityEngine;

public class Skill : Node
{
    private TargetDetector detector;
    private float damage;
    private float range;

    private float lastTime;
    private float cooldown = 2f;

    public Skill(TargetDetector detector, float damage, float range)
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

        if (dist > range)
            return State.Failure;

        if (Time.time >= lastTime + cooldown)
        {
            CharacterStats target = detector.currentTarget.GetComponent<CharacterStats>();

            if (target != null)
            {
                target.TakeDamage(damage, "SKILL");
            }

            lastTime = Time.time;
        }

        return State.Running;
    }
}