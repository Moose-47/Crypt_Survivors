using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Variables and References
    private SoundCreate sndCreate;
    #region GameManager Instance
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    #endregion
    #region Combat Stats
    [SerializeField] private CombatStats stats = new CombatStats();
    public CombatStats Stats => stats;
    [SerializeField] private CombatModifiers combatModifiers = new CombatModifiers();
    public CombatModifiers CombatModifiers => combatModifiers;
    #endregion
    #region Unity Events
    public UnityEvent<int> OnLifeValueChanged;
    public UnityEvent<int> OnMaxLifeGained;
    public UnityEvent<int> OnExpGained;
    public UnityEvent<int> OnLevelUp;
    public UnityEvent<int> OnScoreGained;
    #endregion
    #region Player Instance
    public event Action<GameObject> OnPlayerSpawned;
    [SerializeField] private GameObject playerPrefab;
    private GameObject _playerInstance;
    public GameObject PlayerInstance => _playerInstance;
    #endregion
    #region Player HP + Score + IFrame References
    private int StartingHealth = 4;
    private int _maxHealth = 4;
    public int MaxHealth
    {
        get => _maxHealth;
        set
        {
            _maxHealth = value;
            OnMaxLifeGained?.Invoke(_maxHealth);
        }
    }

    private int _currentHealth = 4;
    public int CurrentHealth
    {
        get => _currentHealth;
        set
        {
            if (value <= 0)
            {
                _currentHealth = value;
                OnLifeValueChanged?.Invoke(_currentHealth);
                Die();
                Debug.LogWarning("Player Dead");
                return;
            }

            _currentHealth = value;
            if (_currentHealth > MaxHealth) _currentHealth = MaxHealth;

            OnLifeValueChanged?.Invoke(_currentHealth);

        }
    }
    private int _score = 0;
    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            Debug.Log(Score);
            OnScoreGained?.Invoke(_score);
        }
    }
    [SerializeField] private float IFrameDuration = 1.5f;
    private bool isInvincible = false;
    public bool isDead = false;
    #endregion
    #region Level Up + Exp
    [SerializeField] private GameObject rewardUIPrefab;
    private int _level = 1;
    public int Level => _level;
    private int xpToLevel = 12;
    public int XPToLevel => xpToLevel;
    private int _exp = 0;
    public int Exp
    {
        get => _exp;
        set
        {
            _exp = value;
            if (_exp >= xpToLevel)
            {
                _exp -= xpToLevel;
                _level++;
                xpToLevel += 3;
                OnLevelUp?.Invoke(_level);
                sndCreate.CreateSound(sndCreate.levelUpSound);
                Instantiate(rewardUIPrefab);
                Time.timeScale = 0f;
            }
            OnExpGained?.Invoke(_exp);

        }
    }
    #endregion
    #region Enemy HP + Wave Count 
    public int enemyHealth = 3;
    public int waveCount;
    #endregion
    #endregion
    private void Awake()
    {
        if (!_instance)
        {
            _instance = this;
            DontDestroyOnLoad(this);
            return;
        }
        Destroy(gameObject);
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
    }

    void Start()
    {
        if (CurrentHealth <= 0) CurrentHealth = StartingHealth;
    }
    
    public void InstantiatePlayer(Transform spawnLocation)
    {
        _playerInstance = Instantiate(playerPrefab, spawnLocation.position, Quaternion.identity);
        OnPlayerSpawned?.Invoke(_playerInstance);
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible) return;
        CurrentHealth -= amount;
        sndCreate = GameObject.FindGameObjectWithTag("SoundCreator").GetComponent<SoundCreate>();
        sndCreate.CreateSound(sndCreate.playerHitSound);
        PlayerInstance.GetComponent<PlayerController>().anim.SetTrigger("Hurt");
        StartCoroutine(IFrames());
    }
    private IEnumerator IFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(IFrameDuration);
        isInvincible = false;
    }
    private void Die()
    {
        isDead = true;
        PlayerInstance.GetComponent<PlayerController>().anim.SetTrigger("Death");
        sndCreate.CreateSound(sndCreate.deathSound);
        StartCoroutine(DeathDelayRoutine());
    }
    private IEnumerator DeathDelayRoutine()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("End Game");
    }
    #region Player Upgrades
    public void UpgradePlayerSpeed(int amount) => _playerInstance.GetComponent<PlayerController>().moveSpeed += amount;
    public void UpgradePlayerHealth(int amount)
    {
        MaxHealth += amount;
        CurrentHealth += amount;
    }
    public void HealPlayer() => CurrentHealth += MaxHealth;
    #endregion
    #region Melee Upgrades
    public void UpgradeMeleeAttackSpeed(float amount) => stats.meleeAtkSpd += amount;
    public void UpgradeMeleeAttackSize(float amount) => stats.meleeSize += amount;
    public void UpgradeMeleeDamage(int amount) => stats.meleeDmg += amount;
    public void UpgradeToSpinSlash() => combatModifiers.slashType = CombatModifiers.SlashType.Spin;
    public void UpgradeToThrust() => combatModifiers.slashType = CombatModifiers.SlashType.Thrust;
    public void UpgradeToSlash() => combatModifiers.slashType = CombatModifiers.SlashType.Slash;
    #endregion
    #region Bow Upgrades
    public void UpgradeBowAttackSpeed(float amount) => stats.bowAtkSpd += amount;
    public void UpgradeArrowSpeed(float amount) => stats.arrowSpd += amount;
    public void UpgradeBowDamage(int amount) => stats.bowDmg += amount;
    public void UpgradeBowPierce() => stats.pierceCount++;
    public void UpgradeBowBurstFire() => combatModifiers.bowFireMode = CombatModifiers.BowFireMode.Burst;
    public void UpgradeBowSpreadShot() => combatModifiers.bowFireMode = CombatModifiers.BowFireMode.Spread3;
    public void UpgradeBowSpreadShotPlus() => combatModifiers.bowFireMode = CombatModifiers.BowFireMode.Spread5;
    #endregion
    #region Spell Upgrades
    public void UpgradeCastingSpeed(float amount) => stats.castingSpd += amount;
    public void UpgradeSpellSize(float amount) => stats.spellSize += amount;
    public void UpgradeSpellDamage(int amount) => stats.spellDmg += amount;
    public void ChangeSpellLightningBolt() => combatModifiers.spellType = CombatModifiers.SpellType.LightningBolt;
    public void ChangeSpellIceFan() => combatModifiers.spellType = CombatModifiers.SpellType.IceFan;
    public void ChangeSpellFireBall() => combatModifiers.spellType = CombatModifiers.SpellType.Fireball;
    #endregion
}
