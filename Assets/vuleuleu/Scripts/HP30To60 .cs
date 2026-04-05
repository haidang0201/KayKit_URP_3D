// Script này dùng cho Behavior Tree (HP 30–60%)

public class HP30To60 : Node
{
    private CharacterStats stats;

    public HP30To60(CharacterStats stats)
    {
        this.stats = stats;
    }

    public override State Evaluate()
    {
        float hp = stats.GetHPPercent();
        return (hp <= 0.6f && hp > 0.3f) ? State.Success : State.Failure;
    }
}