using UnityEngine;

public class movimiento2: MonoBehaviour
{
    public float rapidezDesplazamiento = 10.0f;
    public float gravedad = 9.81f;
    public float sensibilidad = 2.0f; // Mayor sensibilidad para una mejor respuesta

    private CharacterController controller;
    private Vector3 velocidad;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked; // Bloquear el cursor al centro de la pantalla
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
    }

    void RotarJugador()
    {
        // Obtener movimiento del mouse
        float mouseX = Input.GetAxis("Mouse X") * sensibilidad;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;

        // Rotar el jugador en el eje Y (horizontal)
        transform.Rotate(Vector3.up * mouseX);

    }
}
