using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected string enemyName = "Enemy";
    [SerializeField] protected ElementType elementType = ElementType.Fire;
    [SerializeField] protected float baseDamage = 10f;
    [SerializeField] protected float attackRange = 5f;
    [SerializeField] protected float moneyReward = 0f;

    protected Health healthComponent;
    protected bool isDead = false;

    protected virtual void Start()
    {
        healthComponent = GetComponent<Health>();
        if (healthComponent != null)
        {
            healthComponent.OnDeath += OnDeath;
        }
    }

    public virtual void Attack(GameObject target)
    {
        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance <= attackRange)
        {
            Debug.Log($"{enemyName} attacks with {elementType} element!");
        }
    }

    protected virtual void OnDeath()
    {
        isDead = true;
        GameManager.Instance.AddMoney(moneyReward);
        Debug.Log($"{enemyName} defeated! Reward: ${moneyReward}");
        Destroy(gameObject);
    }

    public string GetEnemyName() => enemyName;
    public ElementType GetElementType() => elementType;
    public float GetMoneyReward() => moneyReward;
}
