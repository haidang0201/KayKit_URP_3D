// Script này dùng cho Behavior Tree (không gắn vào object)

public abstract class Node
{
    public enum State { Running, Success, Failure } // trạng thái node
    public State state;

    // hàm chính của node
    public abstract State Evaluate();
}