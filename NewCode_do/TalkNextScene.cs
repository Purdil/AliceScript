using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TalkNextScene : MonoBehaviour
{
    [SerializeField] private Text text;
    [SerializeField] private string nextScene;
    [SerializeField] private string sceneName;
    [SerializeField] private GameObject destroyOB;
    [SerializeField] private GameObject[] activeOB;
    [SerializeField] private string activeString;


    private void Update()
    {
        if (text.text == nextScene)
        {
            if(destroyOB != null)
                Destroy(destroyOB);
            Invoke("NextScene", 2);
            
        }
        if (text.text == activeString && activeString.Length != 0)
        {
            if (destroyOB != null)
                Destroy(destroyOB);
           
            if (activeOB != null && CheakActive())
                Invoke("ActiveOB", 1);
        }
    }
        
            
    public void LoadScene1(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }





    public void NextScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ActiveOB()
    {
       
        foreach (GameObject OB in activeOB)
        {
            OB.SetActive(true);
        }
    }

    public bool CheakActive()
    {
        if(activeOB == null) return false;
        foreach (GameObject OB in activeOB)
        {
            if (!OB.activeSelf)
            {
                return true;
            }
        }
        return false;
    }


}
