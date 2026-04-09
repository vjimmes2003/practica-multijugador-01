using UnityEngine;
using Mirror;

public class PlayerMovement : NetworkBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;

    [Header("Ratón")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxVerticalAngle = 80f;

    [Header("Referencias")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private AudioListener playerAudioListener;
    [SerializeField] private Renderer playerRenderer;

    private float rotacionVertical = 0f;
    private Color colorElegido;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!isLocalPlayer)
        {
            DesactivarCamaraLocal();
        }
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        ActivarCamaraLocal();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ElegirColorAleatorio();
        AplicarColor();
    }

    private void Update()
    {
        if (!isLocalPlayer) return;

        Movimiento();
        VistaCamara();
    }

    private void Movimiento()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        Vector3 direccion = transform.right * moveX + transform.forward * moveZ;
        direccion.Normalize();

        transform.position += direccion * currentSpeed * Time.deltaTime;
    }

    private void VistaCamara()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);

        rotacionVertical -= mouseY;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -maxVerticalAngle, maxVerticalAngle);

        if (cameraPivot != null)
        {
            cameraPivot.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
        }
    }

    private void ActivarCamaraLocal()
    {
        if (playerCamera != null)
            playerCamera.enabled = true;

        if (playerAudioListener != null)
            playerAudioListener.enabled = true;
    }

    private void DesactivarCamaraLocal()
    {
        if (playerCamera != null)
            playerCamera.enabled = false;

        if (playerAudioListener != null)
            playerAudioListener.enabled = false;
    }

    private void ElegirColorAleatorio()
    {
        int eleccion = Random.Range(0, 10);

        switch (eleccion)
        {
            case 0: colorElegido = Color.red; break;
            case 1: colorElegido = Color.green; break;
            case 2: colorElegido = Color.blue; break;
            case 3: colorElegido = Color.yellow; break;
            case 4: colorElegido = Color.cyan; break;
            case 5: colorElegido = Color.magenta; break;
            case 6: colorElegido = new Color(1f, 0.5f, 0f); break;
            case 7: colorElegido = new Color(0.5f, 0f, 1f); break;
            case 8: colorElegido = new Color(1f, 0.75f, 0.8f); break;
            default: colorElegido = Color.white; break;
        }
    }

    private void AplicarColor()
    {
        if (playerRenderer != null)
        {
            playerRenderer.material.color = colorElegido;
        }
    }
}