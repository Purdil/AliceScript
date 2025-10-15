using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AliceAttack : MonoBehaviour
{
    [SerializeField] private GameObject attackEffect;
    private bool CanAttack = true;
    private float AttackCol = 0.5f;


    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && CanAttack)
        {
           GameObject a = Instantiate(attackEffect,transform);
            Vector2 newPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value) - transform.position;
            float rotZ = Mathf.Atan2(newPos.y, newPos.x) * Mathf.Rad2Deg;
            a.transform.position += new Vector3(0, 1) + (Vector3)newPos.normalized;
            AudioManager.Instance.PlaySFX(AudioManager.Instance.aliceAttack);
            a.transform.rotation = Quaternion.Euler(0, 0, rotZ + 90);
            StartCoroutine(Col());
        }
    }

    public IEnumerator Col()
    {
        CanAttack = false;
        yield return new WaitForSeconds(AttackCol);
        CanAttack = true;
    }
}
