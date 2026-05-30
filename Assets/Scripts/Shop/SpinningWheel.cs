using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SpinningWheel : MonoBehaviour
{
    [SerializeField] private float spinCost = 100f;
    [SerializeField] private float spinDuration = 3f;
    [SerializeField] private List<Weapon> wheelWeapons = new List<Weapon>();
    [SerializeField] private CanvasGroup wheelUICanvasGroup;

    private bool isSpinning = false;
    private RectTransform wheelTransform;

    private void Start()
    {
        wheelTransform = GetComponent<RectTransform>();
    }

    public bool Spin()
    {
        if (isSpinning)
        {
            Debug.Log("Wheel is already spinning!");
            return false;
        }

        if (!GameManager.Instance.SpendMoney(spinCost))
        {
            Debug.Log("Insufficient funds to spin the wheel!");
            return false;
        }

        StartCoroutine(SpinCoroutine());
        return true;
    }

    private IEnumerator SpinCoroutine()
    {
        isSpinning = true;
        float elapsedTime = 0f;
        float rotationAmount = 0f;

        while (elapsedTime < spinDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / spinDuration;
            rotationAmount = Mathf.Lerp(0, 360 * 3, progress); // 3 full rotations
            wheelTransform.rotation = Quaternion.Euler(0, 0, rotationAmount);
            yield return null;
        }

        // Select random weapon
        Weapon wonWeapon = wheelWeapons[Random.Range(0, wheelWeapons.Count)];
        GameManager.Instance.UnlockWeapon(wonWeapon);
        GameManager.Instance.EquipWeapon(wonWeapon);

        Debug.Log($"Wheel spin result: {wonWeapon.weaponName}");
        isSpinning = false;
    }

    public float GetSpinCost() => spinCost;
    public bool IsSpinning() => isSpinning;
}
