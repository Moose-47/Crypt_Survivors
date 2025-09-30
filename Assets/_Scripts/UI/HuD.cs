using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class HuD : MonoBehaviour
{
    [Header("Heart UI")]
    public GameObject heartPrefab;
    public Transform heartContainer;

    [Header("XP Bar")]
    public Image xpFill;

    private List<HealthUI> hearts = new List<HealthUI>();

    private void Start()
    {
        GameManager.Instance.OnLifeValueChanged.AddListener(UpdateHearts);
        GameManager.Instance.OnMaxLifeGained.AddListener(AddHeart);
        GameManager.Instance.OnExpGained.AddListener(UpdateXPBar);
        GameManager.Instance.OnLevelUp.AddListener(OnLevelUp);

        InitializeHearts(GameManager.Instance.MaxHealth);
        UpdateHearts(GameManager.Instance.CurrentHealth);
        UpdateXPBar(GameManager.Instance.Exp);
    }

    private void InitializeHearts(int maxHealth)
    {
        for (int i = 0; i < maxHealth; i++)
        {
            GameObject heartGo = Instantiate(heartPrefab, heartContainer);
            HealthUI heart = heartGo.GetComponent<HealthUI>();
            hearts.Add(heart);
        }
    }

    private void AddHeart(int newMaxHealth)
    {
        GameObject heartGO = Instantiate(heartPrefab, heartContainer);
        HealthUI heart = heartGO.GetComponent<HealthUI>();
        hearts.Add(heart);

        UpdateHearts(GameManager.Instance.CurrentHealth);
    }

    private void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].SetFull(i < currentHealth);
        }
    }

    private void UpdateXPBar(int currentXP)
    {
        float xpToLevel = GameManager.Instance.XPToLevel;
        xpFill.fillAmount = currentXP / xpToLevel;
    }
    private void OnLevelUp(int newLevel)
    {
        UpdateXPBar(GameManager.Instance.Exp);
    }
}
