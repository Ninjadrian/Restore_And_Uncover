using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Mobile : MonoBehaviour
{
    public static Mobile Instance { get; private set; }

    public GameObject mobilePanel;
    public GameObject crosshairs;

    public GameObject mainMenuScreen;

    public GameObject introMessages;

    public float delaySeconds = 2.0f;

    public AudioSource audioSource;

    private bool isMobileActive;

    private PlayerControls controls;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        controls = new PlayerControls();

        ClearMessages();

        mainMenuScreen.SetActive(true);
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(delaySeconds);
        ShowMessages("msg_intro_level1", introMessages);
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
        if (GameManager.Instance.gameState == GameState.Play)
        {
            if (controls.Player.Mobile.WasPressedThisFrame())
            {
                MobileUI();
            }
        }
    }

    private void MobileUI()
    {
        isMobileActive = !isMobileActive;
        mobilePanel.SetActive(isMobileActive);
        crosshairs.SetActive(!isMobileActive);
    }

    private void ClearMessages()
    {
        mobilePanel.SetActive(false);
        introMessages.SetActive(false);
    }

    public void ShowMessages(string messageId, GameObject messagesPanel)
    {
        //Si ya se vio, ignorar
        if (PlayerProfiler.Instance != null && PlayerProfiler.Instance.HasSeenMessage(messageId))
            return;

        audioSource.Play();
        ClearMessages();
        messagesPanel.SetActive(true);

        PlayerProfiler.Instance?.MarkMessageSeen(messageId);
    }
}
    
