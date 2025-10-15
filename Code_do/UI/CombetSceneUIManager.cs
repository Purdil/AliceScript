using UnityEngine;
using System.Collections.Generic;

public class CombetSceneUIManager : MonoBehaviour
{
    [SerializeField]private List<GameObject> Buttons;
    public static CombetSceneUIManager Instance { get; private set; }



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnButtons()
    {
        foreach (var button in Buttons)
        {
            button.gameObject.SetActive(true);
        }
    }

    public void OffButtons()
    {
        foreach (var button in Buttons)
        {
            button.gameObject.SetActive(false);
        }
    }


}
