using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CirulateRoom_false2 : MonoBehaviour
{
    [SerializeField] private GameObject noPrePab;
    private CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin;
    private AudioSource audioSource;
    private SceneLoder sceneLoder;
    private Vector2 range;

    public int _count = 100;

    private void Awake()
    {
        sceneLoder = GetComponent<SceneLoder>();
        cinemachineBasicMultiChannelPerlin = FindAnyObjectByType<CinemachineBasicMultiChannelPerlin>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        StartCoroutine(CreatePrePab());
    }



    private IEnumerator CreatePrePab()
    {
        for (int i = 0; i < 5; i++)
        {
            range.x = Random.Range(-500, 500);
            range.y = Random.Range(-300, 300);
            GameObject a = Instantiate(noPrePab, transform);
            a.transform.localPosition = range;
            yield return new WaitForSeconds(0.5f);
        }

        for (int i = 0; i < _count; i++)
        {
            range.x = Random.Range(-500, 500);
            range.y = Random.Range(-300, 300);
            GameObject a =  Instantiate(noPrePab,transform);
            a.transform.localPosition = range;
            cinemachineBasicMultiChannelPerlin.AmplitudeGain += 0.1f;
            Debug.Log($"{i} , {_count}");
        }
        AudioManager.Instance.PlaySFX(AudioManager.Instance.jumpScare);

        yield return new WaitForSeconds(5);
        sceneLoder.SceneLoad();

    }
}
