using UnityEngine;

[RequireComponent(typeof(MovementController))]
[RequireComponent(typeof(AnimationController))]
public abstract class AbstractStateController : MonoBehaviour
{
    //Config Parameters:

    // Cached References:
    [HideInInspector] public MovementController movementController;
    [HideInInspector] public AnimationController animationController;

    // State Parameters and Objects:
    [HideInInspector] public StateMachine stateMachine = null;
    [HideInInspector] public IState startState = null;

    // Unity Events:
    protected virtual void Awake()
    {
        movementController = GetComponent<MovementController>();
        animationController = GetComponent<AnimationController>();
        stateMachine = new StateMachine();
        
        InitializeCombos();
        InitializeStates();
    }
    protected virtual void Start()
    {
        InitializeStateMachine();
    }
    protected virtual void Update()
    {
        stateMachine.PeekCurrentState().ExecuteLogic();
    }
    protected virtual void FixedUpdate()
    {
        stateMachine.PeekCurrentState().ExecutePhysics();
    }

    // Class Functions:
    protected abstract void InitializeCombos();
    protected abstract void InitializeStates();

    protected virtual void InitializeStateMachine()
    {
        stateMachine.Initialize(startState);
    }
}
