using UnityEngine;

public class Weapon : ScriptableObject
{
    [SerializeField] public string weaponName;
    [SerializeField] public string description;
    [SerializeField] public float baseDamage;
    [SerializeField] public float fireRate;
    [SerializeField] public float range;
    [SerializeField] public float cost;
    [SerializeField] public ElementType elementType;
    [SerializeField] public Sprite weaponIcon;
    [SerializeField] public bool isUltimate = false;

    public enum WeaponType
    {
        Gun,
        Staff,
        ElementalAbility,
        Special
    }

    public WeaponType Type { get; set; }

    public void Use()
    {
        Debug.Log($"Using {weaponName} - Damage: {baseDamage}, Element: {elementType}");
    }
}
