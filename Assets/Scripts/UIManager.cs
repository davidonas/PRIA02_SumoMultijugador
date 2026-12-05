using TMPro;
using UnityEngine;
using UnityEngine.UI;    // Componentes de interfaz, como Button.
using Unity.Netcode; // Para la funcionalidad de red.

public class UIManager : MonoBehaviour
{
    // Referencias a los botones de la interfaz.
    public Button hostButton;
    public Button clientButton;
    public Button colorButton;

    // Referencias a los textos de información.
    public TMP_Text statusText;
    public TMP_Text playersText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Asocia cada botón con su método correspondiente.
        hostButton.onClick.AddListener(StartHost);
        clientButton.onClick.AddListener(StartClient);

        // Asociamos el botón Color con el método que gestionará su pulsación.
        // Cada clic ejecutará ChangePlayerColor().
        colorButton.onClick.AddListener(ChangePlayerColor);

        // Cuando se conecte un jugador, ejecuta (Se suscribe) UpdatePlayers.
        NetworkManager.Singleton.OnClientConnectedCallback += UpdatePlayers;

        // Cuando se desconecte un jugador, ejecuta UpdatePlayers.
        NetworkManager.Singleton.OnClientDisconnectCallback += UpdatePlayers;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Inicia la partida como servidor y jugador.
    void StartHost()
    {
        // Inicia NGO en modo Host.
        NetworkManager.Singleton.StartHost();

        // Actualiza el texto de estado local.
        statusText.text = "Modo HOST";
    }

    void StartClient()
    {
        // Conecta este jugador al servidor.
        NetworkManager.Singleton.StartClient();

        // Actualiza el texto de estado local.
        statusText.text = "Modo CLIENTE";
    }

    // Actualiza la lista de jugadores conectados.
    // El parámetro id identifica al cliente que
    // acaba de conectarse o desconectarse.
    void UpdatePlayers(ulong id)
    {
        // Limpia el texto anterior y escribe la cabecera.
        playersText.text = "Jugadores conectados:\n";

        // Recorre la lista de clientes conocidos
        // por el NetworkManager local.
        foreach (var client in
                 NetworkManager.Singleton.ConnectedClientsList)
        {
            // Añade el identificador de cada cliente.
            playersText.text +=
                "Cliente ID: " + client.ClientId + "\n";
        }
    }

    // Este método se ejecuta cuando pulsamos el botón Color.
    private void ChangePlayerColor()
    {
        // Obtenemos el NetworkManager de nuestra instancia del juego.
        NetworkManager manager = NetworkManager.Singleton;

        // Comprobamos que existe y que estamos conectados a una partida.
        // Así evitamos intentar cambiar colores antes de iniciar Host o Client.
        if (manager == null || !manager.IsConnectedClient)
        {
            return;
        }

        // Obtenemos el NetworkObject del jugador local.
        // De este modo identificamos nuestro Sumotori,
        // independientemente de cuántos jugadores haya conectados.
        NetworkObject jugadorLocal = manager.LocalClient.PlayerObject;

        // Comprobamos que el jugador ya tiene su personaje creado.
        if (jugadorLocal == null)
        {
            return;
        }

        // Buscamos el componente PlayerColor en nuestro Sumotori.
        PlayerColor playerColor = jugadorLocal.GetComponent<PlayerColor>();

        // Si encontramos el componente, solicitamos el cambio de color.
        // CambiarColor() se encargará de enviar el RPC al servidor.
        if (playerColor != null)
        {
            playerColor.CambiarColor();
        }
    }

    // Se ejecuta cuando Unity destruye el componente.
    void OnDestroy()
    {
        // Comprueba que el NetworkManager sigue existiendo.
        if (NetworkManager.Singleton == null) return;

        // Cancela las suscripciones para evitar
        // mantener referencias a este componente.
        NetworkManager.Singleton.OnClientConnectedCallback
            -= UpdatePlayers;

        NetworkManager.Singleton.OnClientDisconnectCallback
            -= UpdatePlayers;
    }
}
