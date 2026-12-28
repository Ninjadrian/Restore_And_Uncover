using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject collectionPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Option Panels")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject controlPanel;

    [Header("First Options")]
    [SerializeField] private GameObject firstPauseMenuButton;
    [SerializeField] private GameObject firstOptionsButton;
    [SerializeField] private GameObject firstAudioSlider;
    [SerializeField] private GameObject firstControlButton;
    [SerializeField] private GameObject firstCreditsButton;

    private PlayerControls controls;

    private bool isPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        controls = new PlayerControls();

        Clear();
    }

    private void OnEnable()
    {
        controls?.Player.Enable();
    }

    private void OnDisable()
    {
        controls?.Player.Disable();
    }

    private void Update()
    {
        if (controls.Player.Pause.WasPressedThisFrame()) 
        {
            if (isPaused)
            {
                ResumeGame();
            } else
            {
                PauseGame();
            }
        }
    }

    private void SelectFirstButton(GameObject button)
    {
        if (EventSystem.current == null || button == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
    private void Clear()
    {
        pausePanel?.SetActive(false);
        optionsPanel?.SetActive(false);
        collectionPanel?.SetActive(false);
        creditsPanel?.SetActive(false);

        audioPanel?.SetActive(false);
        videoPanel?.SetActive(false);
        controlPanel?.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        Clear();

        GameManager.Instance.Resume();
    }

    public void PauseGame()
    {
        isPaused = true;

        Menu();

        GameManager.Instance.Pause();

        SelectFirstButton(firstPauseMenuButton);
    }

    public void Menu()
    {
        Clear();
        pausePanel.SetActive(true);
    }

    public void Options()
    {
        Clear();
        optionsPanel.SetActive(true);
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
    }

    public void AudioOptions()
    {
        Clear();
        audioPanel.SetActive(true);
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
    }

    public void ReturnToMainMenu()
    {
        PlayerProfiler.Instance?.SaveProfile();

        isPaused = false;

        GameManager.Instance.Home();

        Instance = null;
        Destroy(gameObject);

        SceneManager.LoadScene("MainMenu");
    }


    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
