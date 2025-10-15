using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class KnightCombetManager : MonoBehaviour
{
    [SerializeField] private GameObject blackBackGround;
    [SerializeField] private TextMeshProUGUI aliceDeadText;
    [SerializeField] private GameObject[] buttons;
    [SerializeField] private Image playerHealthBar;
    [SerializeField] private Image KnightHealthBar;
    [SerializeField] private Do_Player aliceScripte;
    [SerializeField] private Knight knightScripte;

    public static KnightCombetManager Instance { get; private set; }
    private void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Update()
    {
        if (knightScripte.Health >= 0)
        {
           KnightHealthBar.fillAmount = knightScripte.Health / 100;
        }
        if (aliceScripte.Health >= 0)
        {
           playerHealthBar.fillAmount = aliceScripte.Health / 100;
        }
    }

    public IEnumerator PlayerDead()
    {
        blackBackGround.SetActive(true);
        Sequence a = DOTween.Sequence();
        aliceDeadText.gameObject.SetActive(true);
        aliceDeadText.DOFade(1, 5);
        yield return new WaitForSeconds(1);
       foreach (var button in buttons)
        {
            button.gameObject.SetActive(true);
            yield return new WaitForSeconds(1);
        }
    }

    public IEnumerator Clear()
    {
        yield return new WaitForSeconds(4);
        blackBackGround.GetComponent<Image>().color = new Color(0, 0, 0, 0);
        Sequence a = DOTween.Sequence();
        blackBackGround.SetActive(true);
        a.Append(blackBackGround.GetComponent<Image>().DOFade(1,3));
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene("StoryScene 4");
    }
    


}
