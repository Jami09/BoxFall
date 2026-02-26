using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject aboutPanel;

    void Start()
    {
        aboutPanel.SetActive(false);
    }

    public void startGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void shopScene()
    {
        SceneManager.LoadScene("Shop");
    }

}
