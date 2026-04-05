// Script này dùng cho Behavior Tree (bỏ chạy khi HP thấp)

using UnityEngine;

public class Flee : Node
{
    private Transform self;
    private TargetDetector detector;
    private float speed;

    public Flee(Transform self, TargetDetector detector, float speed)
    {
        this.self = self;
        this.detector = detector;
        this.speed = speed;
    }

    public override State Evaluate()
    {
        if (detector.currentTarget == null)
            return State.Failure;

        // chạy ngược lại target
        Vector3 dir = (self.position - detector.currentTarget.position).normalized;
        self.Translate(dir * speed * Time.deltaTime);

        Debug.Log("FLEE");

        return State.Running;
    }
}