using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class TurnQueue : MonoBehaviour
{
    public static Dictionary<string, IHaveTurn> turns = new Dictionary<string, IHaveTurn>(); // key는 Enemy와 Alice의 구분.
    public List<IHaveTurn> turnQueue = new List<IHaveTurn>();

   
    public void SetTrunQueue()
    {
        turnQueue.Clear();
        if (turns.Count != 0)
        { 
           foreach (string name in turns.Keys)
           {
               if (name == "Alice") 
               {
                    turnQueue.Add(turns[name]);
               }
           }
           foreach (string name in turns.Keys)
            {
                if (name != "Alice")
                {
                    turnQueue.Add(turns[name]);
                }

            }
           
        
        }
    }

    public IHaveTurn GetAgent()
    {
        IHaveTurn haveTurn = turnQueue[0];
        SetNextAgent();
        Debug.Log($"반환 Agent {haveTurn}");
        return haveTurn;
    }

         


    public void SetNextAgent()
    {
        turnQueue.Add(turnQueue[0]);
        turnQueue.RemoveAt(0);
    }
       

    public IHaveTurn SetTopTurn(IHaveTurn turnAgent)
    {
        foreach (IHaveTurn turns in turnQueue)
        {
            if (turns == turnAgent)
            {
                turnQueue.Remove(turns);
                turnQueue.Add(turnAgent);
                return GetAgent();
            }
        }
        return default; 
    }

}
      
