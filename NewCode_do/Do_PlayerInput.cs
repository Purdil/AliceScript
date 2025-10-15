using UnityEngine;
using UnityEngine.InputSystem;

public class Do_PlayerInput : MonoBehaviour
{
    public Vector2 _moveDir { get; private set; }
    private void OnMove(InputValue value)
    {
        _moveDir = value.Get<Vector2>();
    }
}
