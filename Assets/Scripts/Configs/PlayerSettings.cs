using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Configs/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackRange = 4f;
    [SerializeField] private float _attackInterval = .5f;

    [Header("Level progression")]

    [SerializeField] private float _expiriencePickupRadius = 1.5f;
    [SerializeField] private int _attackPerLevel = 1;
    [SerializeField] private int _healthPerLevel = 10;
    [SerializeField] private float _speedPerLevel = .1f;
    [SerializeField] private int _baseExpirienceToNextLevel = 20;
    [SerializeField] private int _expirienceGrowthPerLevel = 10;


    public float MoveSpeed => _moveSpeed;
    public int MaxHealth => _maxHealth;
    public int AttackDamage => _attackDamage;
    public float AttackRange => _attackRange;
    public float AttackInterval => _attackInterval;

    public float ExpiriencePickupRadius => _expiriencePickupRadius;
    public int AttackPerLevel => _attackPerLevel;
    public int HealthPerLevel => _healthPerLevel;
    public float SpeedPerLevel => _speedPerLevel;
    public int BaseExpirienceToNextLevel => _baseExpirienceToNextLevel;
    public int ExpirienceGrowthPerLevel => _expirienceGrowthPerLevel;
}