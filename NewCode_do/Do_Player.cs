using UnityEngine;

public class Do_Player : MonoBehaviour, IHealthSystem
{
    [SerializeField] private GameObject aliceAttackEffect;
    public Do_PlayerMovement _playerMovement;
    public Do_PlayerInput _playerInput;

    public float Health { get; set; } = 100;

    public void GetDamage(float damage)
    {
        Health -= damage;
        Health = Mathf.Clamp(Health, 0, 100);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.knightAttack);
        if (Health <= 0)            
        {
            _playerMovement.enabled = false;
            StartCoroutine(KnightCombetManager.Instance.PlayerDead());
        }
        Debug.Log($"{gameObject.name}ÀÇ Ã¼·Â : {Health}");
    }

    private void Awake()
    {
        _playerInput = GetComponent<Do_PlayerInput>();
        _playerMovement = GetComponent<Do_PlayerMovement>();
    }
    private void Update()
    {
        _playerMovement.SetDir(_playerInput._moveDir);
    }
}
