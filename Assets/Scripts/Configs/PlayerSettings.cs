using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Configs/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackRange = 4f;
    [SerializeField] private float _attackInterval = .5f;

    public float MoveSpeed => _moveSpeed;
    public int MaxHealth => _maxHealth;
    public int AttackDamage => _attackDamage;
    public float AttackRange => _attackRange;
    public float AttackInterval => _attackInterval;
}
