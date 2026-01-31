using System;
using System.Collections.Generic;

/// <summary>
/// Generic finite state machine
/// Manages state transitions with validation
/// </summary>
public class StateMachine<T>
{
    private readonly T context;
    private readonly Dictionary<Type, IState<T>> states = new Dictionary<Type, IState<T>>();

    private IState<T> currentState;
    private IState<T> previousState;

    public Type CurrentStateType => currentState?.GetType();
    public Type PreviousStateType => previousState?.GetType();

    public StateMachine(T context)
    {
        this.context = context;
    }

    /// <summary>Register a state</summary>
    public void AddState(IState<T> state)
    {
        Type type = state.GetType();
        if (!states.ContainsKey(type))
        {
            states.Add(type, state);
        }
    }

    /// <summary>Change to a new state</summary>
    public void ChangeState<TState>() where TState : IState<T>
    {
        Type newStateType = typeof(TState);

        if (!states.TryGetValue(newStateType, out IState<T> newState))
        {
            throw new InvalidOperationException($"State {newStateType.Name} not registered!");
        }

        if (currentState != null && currentState.GetType() == newStateType)
        {
            return; // Already in this state
        }

        // Transition
        previousState = currentState;
        currentState?.Exit(context);
        currentState = newState;
        currentState.Enter(context);
    }

    /// <summary>Return to previous state</summary>
    public void RevertToPreviousState()
    {
        if (previousState != null)
        {
            Type previousType = previousState.GetType();
            ChangeState(previousType);
        }
    }

    private void ChangeState(Type stateType)
    {
        if (states.TryGetValue(stateType, out IState<T> state))
        {
            previousState = currentState;
            currentState?.Exit(context);
            currentState = state;
            currentState.Enter(context);
        }
    }

    /// <summary>Update current state</summary>
    public void Update()
    {
        currentState?.Update(context);
    }

    /// <summary>Check if in a specific state</summary>
    public bool IsInState<TState>() where TState : IState<T>
    {
        return currentState != null && currentState is TState;
    }
}