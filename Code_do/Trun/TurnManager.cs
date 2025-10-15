using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public enum AgentWho
{
    Enemy,
    Plyer

}

public class TurnManager : MonoBehaviour
{
    private TurnQueue turnQueue;
    private IHaveTurn _currentAgent;
    public Action NextTurn;
    public static TurnManager Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        turnQueue = GetComponent<TurnQueue>();
        NextTurn += NextTurnStart;
    }
    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            Debug.Log("강제 넘김");
            NextTurn?.Invoke();
        }
    }

    public void NextTurnStart()
    {
 
        Debug.Log("다음 턴");
        turnQueue.GetAgent().MyTurn();

    }

   

    private void OnDestroy()
    {
        NextTurn -= NextTurnStart;
    }

}
