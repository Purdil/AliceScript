using System.Collections;
using UnityEngine;

public class CirulateRoom_false1 : MonoBehaviour
{
   private SceneLoder _sceneLoder;
   [SerializeField] private GameObject _eye1;  
   [SerializeField] private GameObject _eye2;
   private AudioSource _audioSource1;
   [SerializeField] private AudioClip _audioClip1;
   [SerializeField] private AudioClip _audioClip2;
    private void Awake()
    {
        _sceneLoder = GetComponent<SceneLoder>();
        _audioSource1 = GetComponent<AudioSource>();
    }
    private void Start()
    {
        StartCoroutine(Go());
    }

    private IEnumerator Go()
    {
        yield return new WaitForSeconds(3);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.windyThud);
        _eye1.SetActive(true);
        _eye2.SetActive(true);
        yield return new WaitForSeconds(1f);
       AudioManager.Instance.PlaySFX(AudioManager.Instance.morseSos);
        yield return new WaitForSeconds(3);
        _sceneLoder.SceneLoad();
  
    }

}
