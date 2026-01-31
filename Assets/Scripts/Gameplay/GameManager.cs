using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Central game state manager using Singleton pattern
/// Manages game flow and active power-ups
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    [SerializeField] private CharacterMotor playerMotor;
    [SerializeField] private MovementConfig defaultMovementConfig;

    private int score = 0;
    private Dictionary<PowerUp.PowerUpType, PowerUp> activePowerUps;
    private float originalSpeed;
    private float originalJumpHeight;

    public int Score => score;

    public event Action<int> OnScoreChanged;
    public event Action<PowerUp> OnPowerUpActivated;
    public event Action<PowerUp> OnPowerUpExpired;

    void Awake()
    {
        // Singleton enforcement
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        activePowerUps = new Dictionary<PowerUp.PowerUpType, PowerUp>();

        if (defaultMovementConfig != null)
        {
            originalSpeed = defaultMovementConfig.maxSpeed;
            originalJumpHeight = defaultMovementConfig.jumpHeight;
        }
    }

    void Start()
    {
        if (playerMotor == null)
        {
            playerMotor = FindObjectOfType<CharacterMotor>();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
        Debug.Log($"Score: {score}");
    }

    public void ActivatePowerUp(PowerUp powerUp)
    {
        var type = powerUp.Type;

        // Deactivate existing power-up of same type
        if (activePowerUps.TryGetValue(type, out PowerUp existing))
        {
            DeactivatePowerUp(existing);
        }

        // Activate new power-up
        activePowerUps[type] = powerUp;
        ApplyPowerUpEffect(powerUp);

        powerUp.OnExpired += OnPowerUpExpiredHandler;
        OnPowerUpActivated?.Invoke(powerUp);
    }

    private void ApplyPowerUpEffect(PowerUp powerUp)
    {
        if (defaultMovementConfig == null) return;

        switch (powerUp.Type)
        {
            case PowerUp.PowerUpType.Speed:
                defaultMovementConfig.maxSpeed = originalSpeed * powerUp.Multiplier;
                Debug.Log($"Speed boost! New speed: {defaultMovementConfig.maxSpeed}");
                break;

            case PowerUp.PowerUpType.Jump:
                defaultMovementConfig.jumpHeight = originalJumpHeight * powerUp.Multiplier;
                Debug.Log($"Jump boost! New jump height: {defaultMovementConfig.jumpHeight}");
                break;

            case PowerUp.PowerUpType.Invincibility:
                // Implement invincibility logic
                Debug.Log("Invincibility activated!");
                break;
        }
    }

    private void OnPowerUpExpiredHandler(PowerUp powerUp)
    {
        DeactivatePowerUp(powerUp);
    }

    private void DeactivatePowerUp(PowerUp powerUp)
    {
        powerUp.OnExpired -= OnPowerUpExpiredHandler;
        activePowerUps.Remove(powerUp.Type);
        RemovePowerUpEffect(powerUp);
        OnPowerUpExpired?.Invoke(powerUp);
    }

    private void RemovePowerUpEffect(PowerUp powerUp)
    {
        if (defaultMovementConfig == null) return;

        switch (powerUp.Type)
        {
            case PowerUp.PowerUpType.Speed:
                defaultMovementConfig.maxSpeed = originalSpeed;
                Debug.Log("Speed boost expired");
                break;

            case PowerUp.PowerUpType.Jump:
                defaultMovementConfig.jumpHeight = originalJumpHeight;
                Debug.Log("Jump boost expired");
                break;

            case PowerUp.PowerUpType.Invincibility:
                Debug.Log("Invincibility expired");
                break;
        }
    }

    public bool HasPowerUp(PowerUp.PowerUpType type)
    {
        return activePowerUps.ContainsKey(type);
    }
}