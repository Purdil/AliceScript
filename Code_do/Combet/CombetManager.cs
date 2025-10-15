using UnityEngine;

public class CombetManager : MonoBehaviour
{
   private TurnQueue _turnQueue;
   private TurnManager _turnManager;

    private void Awake()
    {
        _turnQueue = FindAnyObjectByType<TurnQueue>();
        _turnManager = FindAnyObjectByType<TurnManager>();
    }

    private void Start()
    {
        _turnQueue.SetTrunQueue();
        _turnManager.NextTurnStart();
    }
}
