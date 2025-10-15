using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Knight : MonoBehaviour, IHealthSystem
{
    [SerializeField] private float attackDistance;
    [SerializeField] private float FarAttackDistance;
    [SerializeField] private Transform target;
    [SerializeField] private float FirstHealth;
    [SerializeField] private float[] AttackDamage; // 1번 attack1 , 2번 attack2, 3번 rush,.
    [SerializeField] private Vector2[] overlepSize; // 1번 attack1 , 2번 attack2, 3번 rush.
    [SerializeField] private LayerMask PlayerLayer;
    [SerializeField] private float Attack2Cool;
    [SerializeField] private float RushCool;
    [SerializeField] private float FireCool;
    [SerializeField] private GameObject FirePrefab;

    private CinemachineImpulseSource _impulseSource;
    private float currentAttack2Cool;
    private float currentRushCool;
    private float currentFireCool;
    private KnightMovement _knightMovement;
    private KnightAniManager _aniManager;
    public event Action aniEnd;
    private Action knightBehavior;
    private bool CanBehavior = true;
    private bool ImDead = false;

    public float Health { get; set; }

    
    private void Awake()
    {
        _knightMovement = GetComponent<KnightMovement>();
        aniEnd = CheakSkill;
        Health = FirstHealth;
       
        _aniManager = GetComponentInChildren<KnightAniManager>();
        knightBehavior = Chase;
        _impulseSource = GetComponent<CinemachineImpulseSource>();
        
    }

    private void Start()
    {
        currentAttack2Cool -= Attack2Cool;
        currentRushCool -= RushCool;
        currentFireCool -= FireCool;
        CheakSkill();
    }

    private void Update()
    {
        if (_knightMovement.moveDir != Vector3.zero)
            _aniManager.animator.SetFloat("Blend", 1);
        else if(_aniManager.animator.GetFloat("Blend") > 0)
            _aniManager.animator.SetFloat("Blend", 0);

        if (_knightMovement.moveDir.x != 0 && _knightMovement.moveDir.x < 0)
            transform.localScale = new Vector3(-1, 1);
        else if(_knightMovement.moveDir.x != 0 && _knightMovement.moveDir.x > 0)
            transform.localScale = new Vector3(1, 1);
        if (Health <= 0 && !ImDead)
        {
            ImDead = true;
            _aniManager.animator.SetBool("IsDead", true);
            _aniManager.animator.speed = 1;
            Debug.Log(_aniManager.animator.speed);
            _knightMovement._rigid.linearVelocity = Vector3.zero;
            StartCoroutine(KnightCombetManager.Instance.Clear());
        }
        if(CanBehavior && !ImDead)
            CheakSkill();
        else
            _knightMovement._rigid.linearVelocity = Vector3.zero;
    }

    private void CheakSkill()
    {
        if (ImDead) return;
        float distance = Vector2.Distance(transform.position, target.position);
        if (distance < attackDistance)
        {
            Collider2D overlep1 = Physics2D.OverlapBox(transform.position + new Vector3(transform.localScale.x * overlepSize[0].x / 2, overlepSize[0].y / 2), overlepSize[0], 0, PlayerLayer);
            Collider2D overlep2 = Physics2D.OverlapBox(transform.position + new Vector3(transform.localScale.x * overlepSize[1].x / 2, overlepSize[1].y / 2), overlepSize[1], 0, PlayerLayer);
            Collider2D overlep = Physics2D.OverlapBox(transform.position + new Vector3(0, overlepSize[2].y / 2), overlepSize[2], 0, PlayerLayer);
            float a = UnityEngine.Random.Range(0, 2);
            if (a == 0 && overlep1 != null && distance < attackDistance)
            {
                
                _knightMovement.Stop();
                 Attack1();
                return;
            }
            else if(overlep2 != null && currentAttack2Cool + Attack2Cool < Time.time && distance < attackDistance)
            {
                _knightMovement.Stop();
                Attack2();
                return;
            }
        }
        else if (distance < FarAttackDistance)
        {
            float a = UnityEngine.Random.Range(0, 2);
            if (a == 0 && currentRushCool + RushCool < Time.time)
            {
                _knightMovement.Stop();
                StartCoroutine(Rush());
                return;
            }
            else if(currentFireCool + FireCool < Time.time)
            {
                _knightMovement.Stop();
                StartCoroutine(Fire());
                return;
            }

            
        }
       
        
        Chase();
      
        
    }

    
    public void Attack1()
    {
        CanBehavior = false;
        _aniManager.SetAttackAni("Attack1", true);
        
        
       

    }

    public void Attack2()
    {
        currentAttack2Cool = Time.time;
        CanBehavior = false;
        _aniManager.SetAttackAni("Attack2", true);
      
        
    }

    public IEnumerator Rush() // 순간이동해서 attack1
    {
        //임마 쓰고 문제 생김
        CanBehavior = false;
        currentRushCool = Time.time;
        int a = UnityEngine.Random.Range(0, 2);
      
        _aniManager.SetAttackAni("Attack1", true);
        _aniManager.animator.speed = 0;
        yield return new WaitForSeconds(1);
        transform.position = target.transform.position + new Vector3(transform.localScale.x * -1f, 0);
        yield return new WaitForSeconds(0.1f);
        _aniManager.animator.speed = 1;
        yield return new WaitForSeconds(2f);
      


    }
    public IEnumerator Fire()
    {
        CanBehavior = false;
        currentFireCool = Time.time;
        Vector2 pos = new Vector2(-1.5f, 3);
        List<GameObject> fires = new List<GameObject>();
        for (int i = 0; i < 5; i++)
        {
            GameObject a = Instantiate(FirePrefab);
            a.GetComponent<FIreDamage>().enabled = false;
            a.GetComponent<Collider2D>().enabled = false;
            a.transform.position = transform.position + (Vector3)pos;
            a.transform.rotation = Quaternion.Euler(0, 0, -90);
            pos += new Vector2(1f,0);
            fires.Add(a);
        }
        yield return new WaitForSeconds(0.5f);
        foreach (GameObject a in fires)
        {
            yield return new WaitForSeconds(0.2f);
            a.GetComponent<FIreDamage>().enabled = true;
            a.GetComponent<Collider2D>().enabled = true;
        }
        yield return new WaitForSeconds(1);
        SetDefurt();

    }


    public void Chase()
    {
      
        _knightMovement.SetDir(target.position - transform.position);
    }

    public void AniEndResult()
    {
        aniEnd?.Invoke();
    }

    private void OnDestroy()
    {
        knightBehavior = null;
        aniEnd -= CheakSkill;
    }
  
    
    public void GetDamage(float damage)
    {
        Health -= damage;
        Health = Mathf.Clamp(Health, 0, 100);
        Debug.Log($"{gameObject.name}, hp : {Health}");
    }
    public void SetDamage(string skillName)
    {
        if (skillName == null) return;
        switch (skillName)
        {
            case "Attack1":
                Collider2D overlep1 = Physics2D.OverlapBox(transform.position + new Vector3(transform.localScale.x * overlepSize[0].x / 2, overlepSize[0].y / 2), overlepSize[0], 0, PlayerLayer);
                if (overlep1 != null)
                {
                    _impulseSource.GenerateImpulse();
                    overlep1.GetComponent<IHealthSystem>().GetDamage(AttackDamage[0]);
                }
                break;
            case "Attack2":
                Collider2D overlep2 = Physics2D.OverlapBox(transform.position + new Vector3(transform.localScale.x * overlepSize[0].x / 2, overlepSize[0].y / 2), overlepSize[1], 0, PlayerLayer);
                if (overlep2 != null)
                {
                    _impulseSource.GenerateImpulse();
                    overlep2.GetComponent<IHealthSystem>().GetDamage(AttackDamage[1]);
                }
                break;
            case "Rush":
                Collider2D overlep = Physics2D.OverlapBox(transform.position + new Vector3(0, overlepSize[0].y / 2), overlepSize[2], 0, PlayerLayer);
                if (overlep != null)
                {
                    overlep.GetComponent<IHealthSystem>().GetDamage(AttackDamage[2]);
                }
                break;
        }
       
    }

    public void SetDefurt()
    {
        CanBehavior = true;
        _aniManager.SetAttackAni("Attack1", false);
        _aniManager.SetAttackAni("Attack2", false);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + new Vector3(transform.localScale.x * overlepSize[0].x / 2, overlepSize[0].y / 2), overlepSize[0]);
        Gizmos.color = Color.black;
        Gizmos.DrawWireCube(transform.position + new Vector3(transform.localScale.x * overlepSize[0].x / 2, overlepSize[1].y / 2), overlepSize[1]);
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position+ new Vector3(0, overlepSize[0].y / 2), overlepSize[2]);
    }

}
