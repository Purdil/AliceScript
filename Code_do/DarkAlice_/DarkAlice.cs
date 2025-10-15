using Code.PathFinder;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum AliceState
{
    Attack,
    Move,
    None

}

public class DarkAlice : Agent, IHealthSystem, IHaveTurn
{
    [SerializeField] private float overlepRediuse;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float minDirection;
    public float Health { get; set; } = 100;
    public float AttackDMG { get; set; } = 15;
    private TurnManager _turnManager;
    private bool _hasTurn = false;
    private PathMovement _pathMovement;


    public AliceState _currentState { get; private set; } = AliceState.None;
    protected override void InitializeComponnents()
    {
        base.InitializeComponnents();
        QueueInMe();
        _turnManager = FindAnyObjectByType<TurnManager>();
        _pathMovement = GetComponentInChildren<PathMovement>();
        SetWho(AgentWho.Plyer);
    }


    private void Update()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (_hasTurn && _currentState == AliceState.Attack && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Attack();
            }
            if (_hasTurn && _currentState == AliceState.Move && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Move();
            }
        }
    }

    private void Attack() 
    {
        
        Collider2D overlep = Physics2D.OverlapCircle(Camera.main.ScreenToWorldPoint(Mouse.current.position.value),overlepRediuse,enemyLayer);
        if (overlep == null)
        {
            Debug.Log("올바른 대상을 선택해 주세요.");
            return;
        }
        else if (Vector2.Distance(transform.position, overlep.gameObject.transform.position) > minDirection)
        {
            Debug.Log("적이 너무 멀리 있습니다.");
            return;
        }
        else
        {
            overlep.gameObject.GetComponent<IHealthSystem>().GetDamage(AttackDMG);
            SkipTurn();
        }
        
    }

    public void GetDamage(float damage)
    {
        Health -= damage;
        Debug.Log($"현재 {gameObject.name}의 체력 : {Health}");
    }
   

    public void MyTurn()
    {
        _hasTurn = true;
        Debug.Log($"앨리스 턴 시작 {_hasTurn}");
        
    }

    public void QueueInMe()
    {
        TurnQueue.turns.Add("Alice",this);
    }

    public void SkipTurn()
    {
        Debug.Log("앨리스 턴 끝");
       _turnManager.NextTurn?.Invoke();
    }

    public void ChangeState(string state)
    {
        AliceState a = AliceState.None;
        switch (state)
        {
            case "Attack":
                 a = AliceState.Attack;
                break;
            case  "Move":
                a = AliceState.Move;
                break;
            case "None":
                a = AliceState.None; 
                break;

        }
        if (_currentState == a)
        {
            _currentState = AliceState.None;
            return;
        }

        _currentState = a;
    }

    public void Move()
    {
        Collider2D overlep = Physics2D.OverlapCircle(Camera.main.ScreenToWorldPoint(Mouse.current.position.value),overlepRediuse,enemyLayer);
        if (overlep != null)
        {
            return;
        }

        int pathCount =_pathMovement.CheakCanMove(Camera.main.ScreenToWorldPoint(Mouse.current.position.value));

        if (pathCount == 0)
        {
            Debug.Log("이동하지 못하는 곳입니다.");
            return;
        }


        _pathMovement.SetDestination(Camera.main.ScreenToWorldPoint(Mouse.current.position.value));
        _currentState = AliceState.None;
    }

   
}

  
