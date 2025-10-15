using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class KnightAniManager : MonoBehaviour
{
    public Animator animator { get; private set; }
    public IHealthSystem targetHealthSystem;
    private Knight _knight;
    private readonly int attack1Hash = Animator.StringToHash("OnAttack1");
    private readonly int attack2Hash = Animator.StringToHash("OnAttack2");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        targetHealthSystem = GameObject.FindGameObjectWithTag("Player").GetComponent<IHealthSystem>();
        _knight = GetComponentInParent<Knight>();
    }
   
    public void SetAttackAni(string name ,bool result)
    {
       
        switch (name)
        {
            case "Attack1":
                animator.SetBool(attack1Hash,result); 
                break;
            case "Attack2":
                animator.SetBool (attack2Hash,result); 
                break;
            
        }
    }

    public void SetDamages(string name)
    {
        _knight.SetDamage(name);
    }
    
    public void AniIsEnd()
    {
        _knight.AniEndResult();
    }

    public void SetD()
    {
        _knight.SetDefurt();
    }
    
   
}
