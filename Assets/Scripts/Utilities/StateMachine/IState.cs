/// <summary>
/// Generic state interface for finite state machine
/// </summary>
/// <typeparam name="T">Context type (e.g., PowerUp, Enemy, GameManager)</typeparam>
public interface IState<T>
{
    /// <summary>Called when entering this state</summary>
    void Enter(T context);

    /// <summary>Called every frame while in this state</summary>
    void Update(T context);

    /// <summary>Called when exiting this state</summary>
    void Exit(T context);
}