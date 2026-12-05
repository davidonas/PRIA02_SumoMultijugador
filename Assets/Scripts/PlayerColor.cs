using Unity.Netcode;
using UnityEngine;

public class PlayerColor : NetworkBehaviour
{

    // Referencia al componente encargado de mostrar
    // el material del cinturón del Sumotori.
    [SerializeField]
    private Renderer cuerpoRenderer;

    // Método público que podremos llamar desde UIManager
    // cuando el jugador pulse el botón Color.
    public void CambiarColor()
    {
        // Solo el propietario del Sumotori puede solicitar
        // el cambio de color de este personaje.
        if (!IsOwner) return;

        // Enviamos la solicitud al servidor.
        SolicitarCambioColorRpc();
    }

    // Este RPC se ejecuta en el servidor.
    [Rpc(SendTo.Server)]
    private void SolicitarCambioColorRpc()
    {
        // Generamos tres valores aleatorios entre 0 y 1
        // correspondientes a los canales rojo, verde y azul.
        Color nuevoColor = new Color(
            Random.value,
            Random.value,
            Random.value
        );

        // Enviamos el nuevo color a todos los jugadores.
        // Utilizamos Color32 porque Unity Netcode puede
        // serializarlo como un tipo de dato de red.
        AplicarColorRpc((Color32)nuevoColor);
    }

    // Este RPC se ejecuta en todos los clientes y en el Host.
    [Rpc(SendTo.ClientsAndHost)]
    private void AplicarColorRpc(Color32 nuevoColor)
    {
        // Modificamos el color del material del cinturón.
        // material crea una instancia del material para
        // evitar modificar el material compartido.
        cuerpoRenderer.material.color = nuevoColor;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
