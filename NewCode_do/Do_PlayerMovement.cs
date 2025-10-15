using UnityEngine;

public class Do_PlayerMovement : MonoBehaviour
{
    [SerializeField] private Animator animator;
   public Vector2 _moveDir { get; private set; }
    public float _moveSpeed { get; private set; } = 5;
   public Rigidbody2D _rigid {  get; private set; }

    private void Awake()
    {
         _rigid = GetComponent<Rigidbody2D>();     
    }

    public void SetDir(Vector2 dir)
    {
        _moveDir = dir;
    }

    private void FixedUpdate()
    {
        _rigid.linearVelocity = _moveSpeed * _moveDir;
    }
    private void Update()
    {
       
        

        if (_moveDir != Vector2.zero)
            animator.SetBool("IsRun", true);
        else
            animator.SetBool("IsRun", false);

       if (_rigid.linearVelocity != Vector2.zero)
        {
          animator.SetFloat("VelocityX", _rigid.linearVelocityX);
          animator.SetFloat("VelocityY", _rigid.linearVelocityY);
        }

    }


}
