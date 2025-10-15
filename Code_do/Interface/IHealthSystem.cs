using UnityEngine;

public interface IHealthSystem
{
    public float Health { get; set; }

    public void GetDamage(float damage);
}
