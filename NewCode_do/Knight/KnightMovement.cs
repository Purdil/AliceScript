using UnityEngine;

public class KnightMovement : MonoBehaviour
{
    public Rigidbody2D _rigid { get; private set; }
    public Vector3 moveDir {  get; private set; }
    public float moveSpeed { get; private set; } = 3f;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _rigid.linearVelocity = moveDir.normalized * moveSpeed;
        
    }

    public void SetDir(Vector3 dir)
    {
        moveDir = dir;
    }
    public void Stop()
    {
        moveDir = Vector3.zero;
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }
}
