// Script này dùng cho Behavior Tree (không gắn vào object)

using System.Collections.Generic;

public class Sequence : Node
{
    private List<Node> nodes; // danh sách node con

    public Sequence(List<Node> nodes)
    {
        this.nodes = nodes;
    }

    // chạy tất cả node theo thứ tự
    public override State Evaluate()
    {
        bool running = false;

        foreach (Node node in nodes)
        {
            State result = node.Evaluate();

            if (result == State.Failure)
                return State.Failure;

            if (result == State.Running)
                running = true;
        }

        return running ? State.Running : State.Success;
    }
}