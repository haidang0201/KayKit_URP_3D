using UnityEngine;

namespace BehaviorTreeSystem
{
    public abstract class Node
    {
        public enum NodeState
        {
            Running,
            Success,
            Failure
        }

        public abstract NodeState Evaluate();
    }

    public class Selector : Node
    {
        private Node[] children;

        public Selector(params Node[] children)
        {
            this.children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (Node child in children)
            {
                NodeState state = child.Evaluate();
                if (state == NodeState.Success)
                    return NodeState.Success;
            }
            return NodeState.Failure;
        }
    }

    public class Sequence : Node
    {
        private Node[] children;

        public Sequence(params Node[] children)
        {
            this.children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (Node child in children)
            {
                NodeState state = child.Evaluate();
                if (state != NodeState.Success)
                    return state;
            }
            return NodeState.Success;
        }
    }
}
