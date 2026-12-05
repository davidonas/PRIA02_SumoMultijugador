using UnityEngine;
using Unity.Netcode;


public class MovementPlayer : NetworkBehaviour //En script con funcionalidades Netcode debemos heredar de NetworkBehaviour en lugar de MonoBehaviour.
{
 
    // Parámetros de movimiento configurables desde el Inspector.
    [Header("Movimiento")]
    public float fuerza = 8f;
    public float maxVelocidad = 50f;

    // Referencia al Rigidbody del personaje.
    private Rigidbody rb;

    void Awake()
    {
        // Obtenemos el Rigidbody del objeto Sumotori.
        rb = GetComponent<Rigidbody>();
        
    }

    // Se ejecuta cuando el personaje aparece oficialmente en la red.
    public override void OnNetworkSpawn()
    {
  

        // Solo el servidor decide la posición inicial del jugador.
        if (IsServer)
        {
            // Generamos una posición aleatoria dentro del tatami.
            Vector3 randomPos = new Vector3(
                Random.Range(-5f, 5f),
                2f,
                Random.Range(-5f, 5f)
            );

            // Asignamos la posición inicial del personaje.
            transform.position = randomPos;
        }
    }


    // FixedUpdate se ejecuta a intervalos constantes, a diferencia del Update que se ejecuta con cada frame, el FixedUpdate puede tener intervalos elegibles por nosotros.
    // Lo utilizamos para trabajar con el movimiento físico.
    void FixedUpdate()
    {
     

        // Si este personaje no nos pertenece, no procesamos
        // las entradas del teclado para él y salimnos del método
        if (!IsOwner) return;

        // Leemos el movimiento horizontal (A/D o flechas).
        float h = Input.GetAxis("Horizontal");

        // Leemos el movimiento vertical (W/S o flechas).
        float v = Input.GetAxis("Vertical");


        // Mostramos los valores de ambos ejes en la consola de Unity.
        Debug.Log($"Horizontal: {h} | Vertical: {v}");

        // Construimos el vector de dirección.
        // Y vale 0 porque el movimiento es sobre el plano XZ.
        Vector3 direction = new Vector3(h, 0, v);

        // Solo enviamos una solicitud si existe movimiento.
        // sqrMagnitude evita calcular una raíz cuadrada.
        if (direction.sqrMagnitude > 0.01f)
        {
            // Solicitamos al servidor que mueva el personaje.
            MoveRequestRpc(direction);
        }
    }

    // Este RPC se ejecuta en el servidor.
    // Recibe la dirección solicitada por el cliente.
    [Rpc(SendTo.Server)]
    private void MoveRequestRpc(Vector3 direction)
    {
        

        rb.AddForce(direction * fuerza, ForceMode.Force);

        // Mostramos la velocidad actual del Rigidbody y si es cinemático.
        // Así comprobamos si las físicas están respondiendo a la fuerza.
        Debug.Log($"Velocidad: {rb.linearVelocity}");


        // Comprobamos si hemos superado la velocidad máxima.
        if (rb.linearVelocity.magnitude > maxVelocidad)
        {
            // Limitamos la velocidad manteniendo su dirección.
            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocidad;
        }

        // Comunicamos la posición a los clientes.
        UpdatePositionClientRpc(transform.position);
    }

    // Este RPC se envía a todos los clientes, incluido el Host.
    [Rpc(SendTo.ClientsAndHost)]
    private void UpdatePositionClientRpc(Vector3 pos)
    {
        // El servidor ya conoce su propia posición.
        // Evitamos sobrescribirla.
        if (IsServer) return;

        // Actualizamos la posición en los demás clientes.
        transform.position = pos;
    }
}
