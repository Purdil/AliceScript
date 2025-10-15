using Unity.Cinemachine;
using UnityEngine;

public class AliceEffect : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private CinemachineImpulseSource CinemachineImpulseSource;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<IHealthSystem>().GetDamage(damage);
            CinemachineImpulseSource.GenerateImpulse();
        }
    }

    public void Dead()
    {
        Destroy(gameObject);
    }
  
}
