using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Do_MazeRoom : MonoBehaviour
{
    public Vector2 _overlapSize;
    [SerializeField] private LayerMask _player;
    [SerializeField] private string _roomName;
    [SerializeField] private bool onGizmo;

    private void Update()
    {
        if (Overlap() && Keyboard.current.fKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(_roomName);
        }
    }
    private bool Overlap()
    {
        Collider2D a = Physics2D.OverlapBox(transform.position, _overlapSize, 0, _player);
        return a;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (_overlapSize.x > 0 && onGizmo)
        {
            Gizmos.DrawCube(transform.position, _overlapSize);
        }
    }
}
