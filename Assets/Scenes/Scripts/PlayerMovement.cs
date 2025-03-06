using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float rapidezDesplazamiento = 10.0f;
    public float gravedad = 9.81f;
    public float sensibilidad = 1.0f;
    public float suavizado = 1.0f;

    private CharacterController controller;
    private Vector3 velocidad;
    private Vector2 mouseMirar;
    private Vector2 suavidadV;
    private Transform cameraTransform;
    private bool isMoving = false;
    private uint pasosEventID; // Guarda el ID del evento de sonido

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        MoverJugador();
        RotarJugador();
    }

    void MoverJugador()
    {
        float movimientoAdelanteAtras = Input.GetAxis("Vertical") * rapidezDesplazamiento;
        float movimientoCostados = Input.GetAxis("Horizontal") * rapidezDesplazamiento;

        Vector3 movimiento = transform.right * movimientoCostados + transform.forward * movimientoAdelanteAtras;
        controller.Move(movimiento * Time.deltaTime);

        if (controller.isGrounded && velocidad.y < 0)
        {
            velocidad.y = -2f;
        }

        velocidad.y -= gravedad * Time.deltaTime;
        controller.Move(velocidad * Time.deltaTime);

        // Control de sonido de pasos sin superposición
        if (movimiento.magnitude > 0 && controller.isGrounded)
        {
            if (!isMoving)
            {
                isMoving = true;
                pasosEventID = AkSoundEngine.PostEvent("pasos", gameObject); // Inicia sonido
            }
        }
        else
        {
            if (isMoving)
            {
                isMoving = false;
                AkSoundEngine.StopPlayingID(pasosEventID); // Detiene sonido actual
            }
        }
    }

    void RotarJugador()
    {
        var md = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        md = Vector2.Scale(md, new Vector2(sensibilidad * suavizado, sensibilidad * suavizado));

        suavidadV.x = Mathf.Lerp(suavidadV.x, md.x, 1f / suavizado);
        suavidadV.y = Mathf.Lerp(suavidadV.y, md.y, 1f / suavizado);

        mouseMirar.x += suavidadV.x;
        mouseMirar.y = Mathf.Clamp(mouseMirar.y + suavidadV.y, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(-mouseMirar.y, 0f, 0f);
        transform.localRotation = Quaternion.Euler(0f, mouseMirar.x, 0f);
    }
}
