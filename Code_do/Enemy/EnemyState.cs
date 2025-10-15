using Code.PathFinder;
using UnityEngine;
using UnityEngine.UI;

public class EnemyState : MonoBehaviour, IComponent
{
    private Agent _owner;
   
    public bool Move(PathMovement pathMovement, Vector3 target)
    {
        int pathCount = pathMovement.CheakCanMove(target);
        Debug.Log($"적이 움직일 수 있나? {pathMovement.CheakCanMove(target)}");
        // 카운트가 0이라면 더이상 이동할 수 없음을 뜻함.
        if(pathCount == 0) return true;
        pathMovement.SetDestination(target);
        return false;
    }

    public virtual void Attack<T>(float damage, T targetCompo) where T : IHealthSystem 
    {
        targetCompo.GetDamage(damage);
        TurnManager.Instance.NextTurn?.Invoke();
    }

    public virtual void Skill()
    {

    }

    public void Initialize(Agent agent)
    {
       _owner = agent;
    }
}
