using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class StartManager : MonoBehaviour
{
    [SerializeField] private GameObject firstbutton;
    [SerializeField] private GameObject secondbutton;
    [SerializeField] private Image firstImage;
    [SerializeField] private Image secondImage;

    private Color normalColor = Color.white;

    private Color serectColor = Color.yellow;

    public void StartPvP()
    {
        PlayerPrefs.SetInt("GameMode",0);

        SceneManager.LoadScene("Main Scenes");
    }

    public void StartCPU()
    {
        PlayerPrefs.SetInt("GameMode", 1);

        SceneManager.LoadScene("Main Scenes");
    }

    public void PlayerFirst()
    {
        firstImage.color = serectColor;
        secondImage.color = normalColor;
        PlayerPrefs.SetInt("PlayerTurn",0);

    }

    public void PlayerSecond()
    {
        firstImage.color = normalColor;
        secondImage.color=serectColor;
        PlayerPrefs.SetInt("PlayerTurn",1);
    }
}
