// InAttackRange.cs
// kiểm tra đã vào tầm đánh chưa

using UnityEngine;

public class InAttackRange : Node
{
    private Transform self;
    private TargetDetector detector;
    private float range;

    public InAttackRange(Transform self, TargetDetector detector, float range)
    {
        this.self = self;
        this.detector = detector;
        this.range = range;
    }

    public override State Evaluate()
    {
        if (detector.currentTarget == null)
            return State.Failure;

        float dist = Vector2.Distance(self.position, detector.currentTarget.position);

        return dist <= range ? State.Success : State.Failure;
    }
}