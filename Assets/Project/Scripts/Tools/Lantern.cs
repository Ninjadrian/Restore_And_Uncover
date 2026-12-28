using UnityEngine;

public class Lantern : MonoBehaviour
{
    public Light lanternLight;

    private PlayerControls controls;

    private bool isTurnedOn = false;

    private void Awake()
    {
        lanternLight.enabled = false;

        controls = new PlayerControls();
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
            if (controls.Player.UseTool.WasPressedThisFrame())
            {
                SwitchLantern();
            }
        }    
    }

    private void SwitchLantern()
    {
        isTurnedOn = !isTurnedOn;
        lanternLight.enabled = isTurnedOn;
    }
}
