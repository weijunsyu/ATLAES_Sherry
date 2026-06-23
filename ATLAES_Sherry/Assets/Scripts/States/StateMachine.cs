using UnityEngine;

public class StateMachine
{
    // Config Parameters:
    private const int STATE_STACK_CAPACITY = 20;

    // Cached References:

    // State Parameters and Objects:
    private FixedStack<IState> stateStack;

    // Class Functions:
    public StateMachine()
    {
        stateStack = new FixedStack<IState>(STATE_STACK_CAPACITY);
    }

    public void Initialize(IState startState)
    {
        stateStack.Push(startState);
        stateStack.Peek().Enter();
    }
    public void ChangeState(IState newState)
    {
        stateStack.Peek().Exit();
        stateStack.Push(newState);
        stateStack.Peek().Enter();
    }
    public IState PeekCurrentState()
    {
        return stateStack.Peek();
    }
    public IState PeekPreviousState()
    {
        return stateStack.PeekNext();
    }
    public IState PopState()
    {
        return stateStack.Pop();
    }

    internal void PrintStates()
    {
        stateStack.Print(Debug.Log);
    }
}
