using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [Header("Main Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject singlePlayerPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject collectionPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Secondary Panels")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject controlPanel;

    [Header("First Buttons")]
    [SerializeField] private GameObject firstMenuButton;
    [SerializeField] private GameObject firstSinglePlayerButton;
    [SerializeField] private GameObject firstOptionsButton;
    [SerializeField] private GameObject firstAudioSlider;
    [SerializeField] private GameObject firstControlButton;
    [SerializeField] private GameObject firstCreditsButton;

    private void Start()
    {
        Menu();        
    }

    private void SelectFirstButton(GameObject button)
    {
        if (EventSystem.current == null || button  == null) 
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }

    public void Clear()
    {
        menuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        singlePlayerPanel.SetActive(false);
        collectionPanel.SetActive(false);
        creditsPanel.SetActive(false);
        
        controlPanel.SetActive(false);
        audioPanel.SetActive(false);
        videoPanel.SetActive(false);
    }

    public void Menu()
    {
        Clear();
        menuPanel.SetActive(true);
        SelectFirstButton(firstMenuButton);
    }

    public void SinglePlayer()
    {
        menuPanel.SetActive(false);
        singlePlayerPanel.SetActive(true);
        SelectFirstButton(firstSinglePlayerButton);
    }

    public void StartSingleGame()
    {
        PlayerProfiler.Instance.StartNewGame();
        InventoryManager.Instance.InitializeInventory();

        GameManager.Instance.Play();
        SceneManager.LoadScene("Level1");
    }

    public void ContinueSingleGame()
    {
        PlayerProfiler.Instance.LoadProfile();

        LevelConfigSO levelConfig = PlayerProfiler.Instance.CurrentLevelConfig;

        if (levelConfig == null || string.IsNullOrEmpty(levelConfig.sceneName))
        {
            return;
        }

        GameManager.Instance.Play();
        SceneManager.LoadScene(levelConfig.sceneName);
    }

    public void Cooperative()
    {

    }

    public void Options()
    {
        Clear();
        optionsPanel.SetActive(true);
        SelectFirstButton(firstOptionsButton);
    }

    public void AudioOptions()
    {
        Clear();
        audioPanel.SetActive(true);
        SelectFirstButton(firstAudioSlider);
    }

    public void VideoOptions()
    {
        Clear();
        videoPanel.SetActive(true);
    }

    public void ControlOptions()
    {
        Clear();
        controlPanel.SetActive(true);
        SelectFirstButton(firstControlButton);
    }

    public void Collection()
    {
        Clear();
        collectionPanel.SetActive(true);
    }

    public void Credits()
    {
        Clear();
        creditsPanel.SetActive(true);  
        SelectFirstButton(firstCreditsButton);
    }

    public void Exit()
    {
        Application.Quit();
    }
}

