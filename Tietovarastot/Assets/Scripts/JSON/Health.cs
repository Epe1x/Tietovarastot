using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private TextMeshProUGUI hpText;

    private int currentHealth;

    public int MaxHealth => maxHealth;

    public int CurrentHealth
    {
        get => currentHealth;
        set
        {
            currentHealth = Mathf.Clamp(value, 0, maxHealth);
            UpdateHPText();
        }
    }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        UpdateHPText();
    }

    public void Modify(int amount)
    {
        CurrentHealth = currentHealth + amount;
        Debug.Log("Health: " + currentHealth);
    }

    private void UpdateHPText()
    {
        if (hpText != null)
            hpText.text = "HP: " + currentHealth;
    }
}
