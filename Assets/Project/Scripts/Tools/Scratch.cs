using UnityEngine;

public class Scratch : MonoBehaviour
{
    public float hitDistance = 1f;
    public ParticleSystem carpetDustEffect;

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
        if (controls.Player.UseTool.WasPressedThisFrame())
        {
            RemoveRugPiece();
        }
    }

    private void RemoveRugPiece()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, hitDistance))
        {
            if (hit.collider.CompareTag("RugPiece"))
            {
                RugPiece piece = hit.collider.GetComponent<RugPiece>();
                if (piece != null) 
                { 
                    piece.Remove();
                    Instantiate(carpetDustEffect, hit.point, Quaternion.identity);
                }
            }
        }
    }
}
