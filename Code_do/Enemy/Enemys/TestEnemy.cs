using Code.PathFinder;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class TestEnemy : Agent, IHaveTurn, IHealthSystem
{
    private static int EnemyCount = 0;
    private DarkAlice _darkAlice;
    private EnemyState _enemyState;
    private Transform _target;
    private PathMovement _pathMovement;
    private TurnManager _turnManager;

    public float Health { get; set; } = 100;
    public float Damage { get; set; } = 10;

   

    protected override void InitializeComponnents()
    {
        base.InitializeComponnents();
        _enemyState = GetCompo<EnemyState>();
        _pathMovement = GetCompo<PathMovement>();
        _darkAlice = FindAnyObjectByType<DarkAlice>();
        _target = _darkAlice.transform;
        _turnManager = FindAnyObjectByType<TurnManager>();
        EnemyCount++;
        SetWho(AgentWho.Enemy);
        QueueInMe();
       
    }
        


    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
          

        }
    }

   

    private IEnumerator Att()
    {
        Debug.Log("상대를 공격합니다");
        yield return null;
    }

    public void GetDamage(float damage)
    {
        Health -= damage;
        Debug.Log($"공격 당함. 현재 체력 : {Health}");
    }

    public void MyTurn()
    {
        if (_enemyState != null)
        {
           if (_enemyState.Move(_pathMovement, _target.position))
            {
                Debug.Log("플레이어 어택");
                _enemyState.Attack(Damage, _darkAlice);
            }
        }

      
    }

    public void SkipTurn()
    {
       _turnManager.NextTurn?.Invoke();
    }

    public void QueueInMe()
    {
        TurnQueue.turns.Add($"Enemy{EnemyCount}", this);
    }
}
