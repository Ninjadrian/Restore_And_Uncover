using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;

public class Fabrication : MonoBehaviour
{
    public GameObject fabricationPanel;

    public Image blueprint;
    public Image result;

    public TMP_Text metalAmount;
    public TMP_Text plasticAmount;
    public TMP_Text cardboardAmount;
    public TMP_Text electronicAmount;

    [SerializeField] private GameObject firstButton;

    public int indexFabricationItem = 0;

    private bool isFabricationActive;

    private bool canFabricate = false;

    private PlayerControls controls;

    private void Awake()
    {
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
        if (GameManager.Instance.gameState == GameState.Play ||
            GameManager.Instance.gameState == GameState.Fabricate)
        {
            if (controls.Player.Fabrication.WasPressedThisFrame())
            {
                Fabricate();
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

    public void Fabricate()
    {        
        isFabricationActive = !isFabricationActive;
        fabricationPanel.SetActive(isFabricationActive);  

        SelectFirstButton(firstButton);

        if (isFabricationActive)
        {
            GameManager.Instance.Fabrication();
            FabricationItem(indexFabricationItem);
        }
        else
        {
            GameManager.Instance.Play();
        }
    }

    private void FabricationItem(int index)
    {
        var item = InventoryManager.Instance.unlockedBlueprints[index];
        blueprint.sprite = item.icon;

        int metal = InventoryManager.Instance.GetMaterialCount(MaterialType.Metal);
        int plastic = InventoryManager.Instance.GetMaterialCount(MaterialType.Plastic);
        int cardboard = InventoryManager.Instance.GetMaterialCount(MaterialType.Cardboard);
        int electronic = InventoryManager.Instance.GetMaterialCount(MaterialType.Electronic);

        metalAmount.text = metal + "/" + item.metalAmount.ToString();
        plasticAmount.text = plastic + "/" + item.plasticAmount.ToString();
        cardboardAmount.text = cardboard + "/" + item.cardboardAmount.ToString();
        electronicAmount.text = electronic + "/" + item.electronicAmount.ToString();

        result.sprite = item.resultTool.icon;

        if (metal >= item.metalAmount && plastic >= item.plasticAmount && 
            cardboard >= item.cardboardAmount && electronic >= item.electronicAmount) 
        {
            canFabricate = true;
        }
        else
        {
            canFabricate = false;
        }
    }

    public void FabricateButton()
    {
        if (!canFabricate)
            return;

        var item = InventoryManager.Instance.unlockedBlueprints[indexFabricationItem];

        InventoryManager.Instance.RemoveRecyclables(MaterialType.Metal, item.metalAmount);
        InventoryManager.Instance.RemoveRecyclables(MaterialType.Plastic, item.plasticAmount);
        InventoryManager.Instance.RemoveRecyclables(MaterialType.Cardboard, item.cardboardAmount);
        InventoryManager.Instance.RemoveRecyclables(MaterialType.Electronic, item.electronicAmount);

        InventoryManager.Instance.AddTool(item.resultTool);

        FabricationItem(indexFabricationItem);
    }

    public void Next()
    {
        if (indexFabricationItem >= InventoryManager.Instance.unlockedBlueprints.Count - 1) return;

        indexFabricationItem += 1;
        FabricationItem(indexFabricationItem);
    }

    public void Previous()
    {
        if (indexFabricationItem == 0) return;

        indexFabricationItem -= 1;
        FabricationItem(indexFabricationItem);
    }
}
