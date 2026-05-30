using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private List<Weapon> availableWeapons = new List<Weapon>();
    [SerializeField] private CanvasGroup shopUICanvasGroup;
    private bool isShopOpen = false;

    public static ShopManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void OpenShop()
    {
        isShopOpen = true;
        shopUICanvasGroup.alpha = 1f;
        shopUICanvasGroup.blocksRaycasts = true;
        Debug.Log("Shop opened");
    }

    public void CloseShop()
    {
        isShopOpen = false;
        shopUICanvasGroup.alpha = 0f;
        shopUICanvasGroup.blocksRaycasts = false;
        Debug.Log("Shop closed");
    }

    public bool BuyWeapon(Weapon weapon)
    {
        if (GameManager.Instance.SpendMoney(weapon.cost))
        {
            GameManager.Instance.UnlockWeapon(weapon);
            Debug.Log($"Purchased: {weapon.weaponName}");
            return true;
        }
        return false;
    }

    public List<Weapon> GetAvailableWeapons() => availableWeapons;
    public bool IsShopOpen() => isShopOpen;
}
