using UnityEngine;

public class ToolHotKeys : MonoBehaviour
{
    public ToolRig toolRig;

    private PlayerControls controls;
    private int currentIndex = -1;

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
        if (controls.Player.Tool1.WasPressedThisFrame()) EquipSlot(0);
        if (controls.Player.Tool2.WasPressedThisFrame()) EquipSlot(1);
        if (controls.Player.Tool3.WasPressedThisFrame()) EquipSlot(2);
        if (controls.Player.Tool4.WasPressedThisFrame()) EquipSlot(3);
        if (controls.Player.Tool5.WasPressedThisFrame()) EquipSlot(4);

        if (controls.Player.NextTool.WasPressedThisFrame()) EquipSlot(currentIndex + 1);
        if (controls.Player.PreviousTool.WasPressedThisFrame()) EquipSlot(currentIndex - 1);

        float scroll = controls.Player.ToolScroll.ReadValue<float>();

        if (scroll > 0) 
        {
            EquipSlot(currentIndex + 1);
        }
        else if (scroll < 0) 
        {
            EquipSlot(currentIndex - 1);
        }
    }

    void EquipSlot(int index)
    {
        var inv = InventoryManager.Instance.inventoryTools;
        if (index < 0 || index >= inv.Count) return;

        toolRig.Equip(inv[index]);
        currentIndex = index;
    }

}
