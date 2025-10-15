using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundBoxMove : MonoBehaviour
{
    private AudioSource[] m_AudioSource;
    [SerializeField] private GameObject text;
    private void Awake()
    {
        m_AudioSource = GetComponents<AudioSource>();
        OffSound();
    }

    private void Start()
    {
        text.SetActive(true);
        Invoke("OnSound", 1f);
    }

    private void OffSound()
    {
        foreach (AudioSource source in m_AudioSource)
        {
            source.Stop();
        }
    }

    private void OnSound()
    {
        foreach (AudioSource source in m_AudioSource)
        {
            source.Play();
        }
    }
    private void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.position += new Vector3(0, 0.01f);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            transform.position += new Vector3(0, -0.01f);
        }
    }
}
