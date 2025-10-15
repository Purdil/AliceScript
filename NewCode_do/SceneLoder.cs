using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoder : MonoBehaviour
{
    [SerializeField] private string LoadSceneName;



    public void SceneLoad()
    {
        SceneManager.LoadScene(LoadSceneName);
    }
}
