using System;
using System.ComponentModel;
using UnityEngine;

public class AgentRenderer : MonoBehaviour , IComponent
{
    public bool IsFacingRight { get; private set; } = true;

    private Agent _owner;
    private SpriteRenderer _spriteRenderer;
    private AgentMover _mover;

    public void Initialize(Agent agent)
    {
        _owner = agent;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _mover = _owner.GetCompo<AgentMover>();

        _mover.OnSpeedChange += HandleSpeedChange;
    }

    private void OnDestroy()
    {
        _mover.OnSpeedChange -= HandleSpeedChange;
    }

    private void HandleSpeedChange(Vector2 speed)
    {
       if (IsFacingRight && speed.x < 0 || !IsFacingRight && speed.x > 0)
        {
            Flip();
        }
    }

    private void Flip()
    {
        IsFacingRight = !IsFacingRight;
        float yAngle = IsFacingRight ? 0 : 180f;

        _owner.transform.localEulerAngles = new Vector3(0,yAngle, 0);
    }
}
