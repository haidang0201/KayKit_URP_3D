// Script này dùng cho Behavior Tree (HP < 30%)

public class HPBelow30 : Node
{
    private CharacterStats stats;

    public HPBelow30(CharacterStats stats)
    {
        this.stats = stats;
    }

    public override State Evaluate()
    {
        return stats.GetHPPercent() <= 0.3f ? State.Success : State.Failure;
    }
}