using UnityEngine;

public class Boss : Enemy
{
    [SerializeField] private string bossName = "Boss";
    [SerializeField] private float phase2HealthThreshold = 0.5f; // Trigger phase 2 at 50% health
    [SerializeField] private float phase3HealthThreshold = 0.25f; // Trigger phase 3 at 25% health

    private int currentPhase = 1;

    protected override void Start()
    {
        base.Start();
        enemyName = bossName;
        moneyReward = 1111f; // Boss reward
        Debug.Log($"{bossName} has appeared!");
    }

    protected override void OnDeath()
    {
        Debug.Log($"{bossName} defeated! Final reward: ${moneyReward}");
        base.OnDeath();
    }

    public virtual void UpdatePhase()
    {
        if (healthComponent == null) return;

        float healthPercent = healthComponent.GetHealthPercentage();

        if (healthPercent <= phase3HealthThreshold && currentPhase < 3)
        {
            EnterPhase3();
            currentPhase = 3;
        }
        else if (healthPercent <= phase2HealthThreshold && currentPhase < 2)
        {
            EnterPhase2();
            currentPhase = 2;
        }
    }

    protected virtual void EnterPhase2()
    {
        Debug.Log($"{bossName} enters Phase 2!");
        // Increase attack power, add new attacks
    }

    protected virtual void EnterPhase3()
    {
        Debug.Log($"{bossName} enters Phase 3! ULTIMATE POWER!");
        // Maximum power, special attacks
    }

    public int GetCurrentPhase() => currentPhase;
}
