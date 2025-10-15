using System;
using UnityEngine;

public class AgentMover : MonoBehaviour , IComponent
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private new Rigidbody2D rigidbody;
    private Agent _owner;
    private Vector2 _movementInput;

    public Action<Vector2> OnSpeedChange;
    public void Initialize(Agent agent)
    {
        _owner = agent;
    }

    // 이 스탑이 실행 될 때 넘겨줘야 함. 턴을.
    public void StopImmediately()
    {
        _movementInput = Vector2.zero;
        rigidbody.linearVelocity = Vector2.zero; 
    }

    public void SetMovementInput(Vector2 input)
    {
        _movementInput = input.normalized;
    }

    private void FixedUpdate()
    {
        rigidbody.linearVelocity = _movementInput * moveSpeed;

        OnSpeedChange?.Invoke(rigidbody.linearVelocity);
    }
}
