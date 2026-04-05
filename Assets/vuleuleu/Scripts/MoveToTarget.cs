// Script này dùng cho Behavior Tree (di chuyển tới target)

using UnityEngine;

public class MoveToTarget : Node
{
    private Transform self;
    private TargetDetector detector;
    private float speed;

    public MoveToTarget(Transform self, TargetDetector detector, float speed)
    {
        this.self = self;
        this.detector = detector;
        this.speed = speed;
    }

    public override State Evaluate()
    {
        if (detector.currentTarget == null)
            return State.Failure;

        // di chuyển tới target
        self.position = Vector3.MoveTowards(
            self.position,
            detector.currentTarget.position,
            speed * Time.deltaTime
        );

        Debug.Log("MOVE");

        return State.Running;
    }
}