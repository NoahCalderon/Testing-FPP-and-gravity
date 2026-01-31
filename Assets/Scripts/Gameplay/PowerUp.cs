using UnityEngine;
using System;

/// <summary>
/// Power-up collectible with state machine
/// Demonstrates FSM usage
/// </summary>
public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Speed, Jump, Invincibility }

    [SerializeField] private PowerUpType type;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float multiplier = 2f;

    public PowerUpType Type => type;
    public float Duration => duration;
    public float Multiplier => multiplier;

    private StateMachine<PowerUp> stateMachine;
    public StateMachine<PowerUp> StateMachine => stateMachine;

    public event Action<PowerUp> OnCollected;
    public event Action<PowerUp> OnActivated;
    public event Action<PowerUp> OnExpired;

    void Awake()
    {
        stateMachine = new StateMachine<PowerUp>(this);

        // Register states
        stateMachine.AddState(new IdleState());
        stateMachine.AddState(new ActiveState());
        stateMachine.AddState(new ExpiredState());

        // Start in idle state
        stateMachine.ChangeState<IdleState>();
    }

    void Update()
    {
        stateMachine.Update();
    }

    public void Collect()
    {
        OnCollected?.Invoke(this);
        stateMachine.ChangeState<ActiveState>();
    }

    // State implementations as nested classes
    private class IdleState : IState<PowerUp>
    {
        public void Enter(PowerUp powerUp)
        {
            // Visual: Idle animation (rotate, bob, etc.)
        }

        public void Update(PowerUp powerUp)
        {
            // Rotate for visibility
            powerUp.transform.Rotate(Vector3.up, 50f * Time.deltaTime);
        }

        public void Exit(PowerUp powerUp)
        {
            // Stop visual effects
        }
    }

    private class ActiveState : IState<PowerUp>
    {
        private float timeRemaining;

        public void Enter(PowerUp powerUp)
        {
            timeRemaining = powerUp.Duration;
            powerUp.OnActivated?.Invoke(powerUp);

            // Hide visual (collected)
            var renderer = powerUp.GetComponent<Renderer>();
if (renderer != null)
{
    renderer.enabled = false;
}

var collider = powerUp.GetComponent<Collider>();
if (collider != null)
{
    collider.enabled = false;
}

        }

        public void Update(PowerUp powerUp)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0)
            {
                powerUp.StateMachine.ChangeState<ExpiredState>();
            }
        }

        public void Exit(PowerUp powerUp)
        {
            powerUp.OnExpired?.Invoke(powerUp);
        }
    }

    private class ExpiredState : IState<PowerUp>
    {
        public void Enter(PowerUp powerUp)
        {
            // Return to pool or destroy
            Destroy(powerUp.gameObject);
        }

        public void Update(PowerUp powerUp) { }
        public void Exit(PowerUp powerUp) { }
    }
}