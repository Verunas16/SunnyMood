using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button chooseLevelButton;
    [SerializeField] private LevelPanelManager panel;

    private int currentLevel;
    private AudioSource buttonClick;
    // Start is called before the first frame update
    void Start()
    {
        buttonClick = GetComponent<AudioSource>();
        playButton.onClick.AddListener(OnPlayButtonClick);
        exitButton.onClick.AddListener(OnExitButtonClick);
        chooseLevelButton.onClick.AddListener(OnChooseLevelButtonClick);
        currentLevel = PlayerPrefs.GetInt("Level Completed", 0) + 1;
    }
    private void OnPlayButtonClick()
    {
        buttonClick.Play();
        SceneManager.LoadScene(currentLevel);
    }
    private void OnExitButtonClick() 
    {
        buttonClick.Play();
        Application.Quit();
    }
    private void OnChooseLevelButtonClick()
    {
        buttonClick.Play();
        panel.gameObject.SetActive(true);
        panel.DisableButtons(currentLevel);
        panel.SetAudio(buttonClick);
    }
}
