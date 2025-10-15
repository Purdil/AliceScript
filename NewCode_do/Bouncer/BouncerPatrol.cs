using System.Collections.Generic;
using UnityEngine;


public class BouncerPatrol : MonoBehaviour
{
    [SerializeField] private LayerMask player;
    [SerializeField] private List<Vector2> Points;
    [SerializeField] private Vector2 overlapBoxSize;
    [SerializeField] private bool flip;
    private Vector2 currentPosition;
    private Vector2 currentPoint;
    private Rigidbody2D _rigid;
    private Vector2 _moveInput;
    private Vector2 _beforePosition;
    private float _moveSpeed = 5;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        currentPosition = transform.position;
        _beforePosition = transform.position;
        currentPoint = Points[0];

    }

    public bool OverLap()
    {
        Collider2D[] overlapBox = Physics2D.OverlapBoxAll(flip ? new Vector2(transform.position.x, transform.position.y - overlapBoxSize.y / 2)
            : new Vector2(transform.position.x, transform.position.y + overlapBoxSize.y / 2), overlapBoxSize, 0, player);
        
        foreach (Collider2D col in overlapBox)
        {
            if (col)
            {
                return col;
            }          
        }
        return false;
    }

    private void FixedUpdate()
    {
        _rigid.linearVelocity = _moveInput * _moveSpeed;

        if (CheckArrived() == false)
        {
            _moveInput = GoingPoint() - (Vector2)transform.position;
        }
        else
        {
            _moveInput = Vector2.zero;
        }
    }

    private Vector2 GoingPoint()
    {
        currentPosition = transform.position;
        if (CheckArrived())
        {
            Vector2 a = Points[0];
            Points.Remove(a);
            Points.Add(a);
        }
        Debug.Log(Points[0]);
        return Points[0];
    }
       
       

        

    private bool CheckArrived()
    {
        Vector2 destination = GoingPoint();
        Vector2 currentPosition = transform.position;
        Vector2 beforeDirection = (destination - _beforePosition).normalized;
        Vector2 currentDirection = (destination - currentPosition).normalized;

        if (Vector2.Dot(beforeDirection, currentDirection) <= 0 || Vector2.Distance(destination, currentPosition) < 0.01f)
        {
            return true;
        }
        return false;
    }
    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (overlapBoxSize != Vector2.zero)
        {
            Gizmos.DrawCube(flip ? new Vector2(transform.position.x, transform.position.y - overlapBoxSize.y / 2)
            : new Vector2(transform.position.x, transform.position.y + overlapBoxSize.y / 2), overlapBoxSize);
        }
    }

}
