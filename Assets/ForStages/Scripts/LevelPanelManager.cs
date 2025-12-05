using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelPanelManager : MonoBehaviour
{
    [SerializeField] private Button Level1Button;
    [SerializeField] private Button Level2Button;
    [SerializeField] private Button Level3Button;
    [SerializeField] private Button CloseButton;

    private AudioSource buttonClick;
    // Start is called before the first frame update
    void Start()
    {
        Level1Button.onClick.AddListener(OnLevel1ButtonClicked);
        Level2Button.onClick.AddListener(OnLevel2ButtonClicked);
        Level3Button.onClick.AddListener(OnLevel3ButtonClicked);
        CloseButton.onClick.AddListener(OnCloseButtonClicked);
    }

    public void DisableButtons(int level)
    {
        if (level < 2)
        {
            Level2Button.interactable = false;
        }
        if (level < 3)
        {
            Level3Button.interactable = false;
        }
    }
    private void OnLevel1ButtonClicked()
    {
        buttonClick.Play();
        SceneManager.LoadScene(1);
    }
    private void OnLevel2ButtonClicked()
    {
        buttonClick.Play();
        SceneManager.LoadScene(2);
    }
    private void OnLevel3ButtonClicked()
    {
        buttonClick.Play();
        SceneManager.LoadScene(3);
    }
    private void OnCloseButtonClicked()
    {
        buttonClick.Play();
        gameObject.SetActive(false);
    }
    public void SetAudio(AudioSource audio)
    {
        buttonClick = audio;
    }
}
