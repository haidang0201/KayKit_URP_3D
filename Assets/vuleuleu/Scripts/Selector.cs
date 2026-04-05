// Script này dùng cho Behavior Tree (không gắn vào object)

using System.Collections.Generic;

public class Selector : Node
{
    private List<Node> nodes; // danh sách node con

    public Selector(List<Node> nodes)
    {
        this.nodes = nodes;
    }

    // chọn node đầu tiên thành công
    public override State Evaluate()
    {
        foreach (Node node in nodes)
        {
            State result = node.Evaluate();

            if (result == State.Success || result == State.Running)
                return result;
        }

        return State.Failure;
    }
}