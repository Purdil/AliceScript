using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class FIreDamage : MonoBehaviour
{
    private Transform target;
    [SerializeField] private float minDirection;
    [SerializeField] protected float speed;
    [SerializeField] protected float damage;

    private bool IsTracking = true;
    private Rigidbody2D _rigid;
   private IHealthSystem healthSystem;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        target = FindAnyObjectByType<Do_Player>().GetComponent<Transform>();
        healthSystem = target.GetComponent<IHealthSystem>();
    }
    private void Start()
    {
        StartCoroutine(Dead());
        Moving();
    }
    private void FixedUpdate()
    {
        
        if (Vector2.Distance(transform.position, target.position) > minDirection && IsTracking)
        {
            Moving();
        }
        else
            IsTracking = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            healthSystem.GetDamage(damage);
            Destroy(gameObject);
        }
    }
   private IEnumerator Dead()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }
    private void Moving()
    {
        Vector2 dir = target.position + target.up - transform.position;
        _rigid.linearVelocity = dir.normalized * speed;
        Vector2 newPos = target.transform.position - transform.position;
        float rotZ = Mathf.Atan2(newPos.y, newPos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ);
    }



}
