using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float playerStartingMoney = 0f;
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private bool isGamePaused = false;

    private float playerMoney;
    private List<Weapon> unlockedWeapons = new List<Weapon>();
    private Weapon currentWeapon;

    // Events
    public delegate void MoneyChangedDelegate(float newMoney);
    public event MoneyChangedDelegate OnMoneyChanged;

    public delegate void WeaponChangedDelegate(Weapon newWeapon);
    public event WeaponChangedDelegate OnWeaponChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        playerMoney = playerStartingMoney;
    }

    // Money System
    public void AddMoney(float amount)
    {
        playerMoney += amount;
        OnMoneyChanged?.Invoke(playerMoney);
        Debug.Log($"Money added: ${amount}. Total: ${playerMoney}");
    }

    public bool SpendMoney(float amount)
    {
        if (playerMoney >= amount)
        {
            playerMoney -= amount;
            OnMoneyChanged?.Invoke(playerMoney);
            Debug.Log($"Money spent: ${amount}. Remaining: ${playerMoney}");
            return true;
        }
        Debug.LogWarning("Insufficient funds!");
        return false;
    }

    public float GetMoney() => playerMoney;

    // Weapon System
    public void UnlockWeapon(Weapon weapon)
    {
        if (!unlockedWeapons.Contains(weapon))
        {
            unlockedWeapons.Add(weapon);
            Debug.Log($"Weapon unlocked: {weapon.weaponName}");
        }
    }

    public void EquipWeapon(Weapon weapon)
    {
        if (unlockedWeapons.Contains(weapon))
        {
            currentWeapon = weapon;
            OnWeaponChanged?.Invoke(weapon);
            Debug.Log($"Weapon equipped: {weapon.weaponName}");
        }
    }

    public Weapon GetCurrentWeapon() => currentWeapon;
    public List<Weapon> GetUnlockedWeapons() => unlockedWeapons;

    // Game State
    public void PauseGame() => isGamePaused = true;
    public void ResumeGame() => isGamePaused = false;
    public bool IsGamePaused() => isGamePaused;
    public int GetCurrentLevel() => currentLevel;
    public void ProgressToNextLevel() => currentLevel++;
}
