// Script này dùng cho Behavior Tree (kiểm tra HP > 60%)

public class HPAbove60 : Node
{
    private CharacterStats stats;

    public HPAbove60(CharacterStats stats)
    {
        this.stats = stats;
    }

    public override State Evaluate()
    {
        return stats.GetHPPercent() > 0.6f ? State.Success : State.Failure;
    }
}