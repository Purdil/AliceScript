using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private Vector3 OverlapSize;
    [SerializeField] private LayerMask player;
    [SerializeField] private float PadPower;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private bool onDwn;
    [SerializeField] private bool onLeft;
    [SerializeField] private bool onRight;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    public bool OverLapBox()
    {
        
        Collider2D[] overlap = Physics2D.OverlapBoxAll(transform.position + (onDwn ? new Vector3(0, -1) : onLeft ? new Vector3(-1 , 0) : onRight ? new Vector3(1,0) : new Vector3(0,1)), OverlapSize, 0, player);
        foreach (Collider2D col in overlap)
        {
            if (col)
                return col;
        }
        return false;    
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (OverLapBox())
        {
            collision.gameObject.TryGetComponent(out Rigidbody2D rigid);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.jumpVFX);
            if (onLeft)
            {
                rigid.AddForce(new Vector2(-PadPower, 0));
            }
            else if (onRight)
            {
                rigid.AddForce(new Vector2(PadPower, 0));
            }
            else if (onDwn)
            {
                rigid.AddForce(new Vector2(0, -PadPower));
            }
            else
            {
                rigid.AddForce(new Vector2(0, PadPower ));
            }

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (OverlapSize != Vector3.zero)
        {
            Gizmos.DrawCube(transform.position + (onDwn ? new Vector3(0 , -1) : onLeft ? new Vector3(-1, 0) : onRight ? new Vector3(1, 0) : new Vector3(0, 1)), OverlapSize);
        }
    }
}
