using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class ArcadeButtonEvent : UnityEvent<bool> { }

public class ArcadeSerialInput : MonoBehaviour
{
    public static ArcadeSerialInput Instance { get; private set; }

    [Header("Serial Connection")]
    [SerializeField] private bool keyboardSimulation = false;
    private string portName;
    [SerializeField] private int baudRate = 115200;

    [Header("Keyboard Simulation")]
    [SerializeField] private KeyCode redKey = KeyCode.Alpha1;
    [SerializeField] private KeyCode yellowKey = KeyCode.Alpha2;
    [SerializeField] private KeyCode purpleKey = KeyCode.Alpha3;
    [SerializeField] private KeyCode blueKey = KeyCode.Alpha4;
    [SerializeField] private KeyCode selectKey = KeyCode.Alpha5;

    [Header("Button Events")]
    public ArcadeButtonEvent onRedChanged = new ArcadeButtonEvent();
    public ArcadeButtonEvent onYellowChanged = new ArcadeButtonEvent();
    public ArcadeButtonEvent onPurpleChanged = new ArcadeButtonEvent();
    public ArcadeButtonEvent onBlueChanged = new ArcadeButtonEvent();
    public ArcadeButtonEvent onSelectChanged = new ArcadeButtonEvent();

    private const int ButtonCount = 5;
    private readonly bool[] buttonStates = new bool[ButtonCount];
    private readonly ConcurrentQueue<string> incomingLines =
        new ConcurrentQueue<string>();

    private SerialPort serialPort;
    private Thread serialThread;
    private volatile bool keepReading;

    private static readonly string[] ButtonNames =
    {
        "Red", "Yellow", "Purple", "Blue", "Select"
    };

    private void Awake()
    {
        // Mantener una sola instancia durante los cambios de escena.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Asegurar que los eventos estén inicializados.
        if (onRedChanged == null) onRedChanged = new ArcadeButtonEvent();
        if (onYellowChanged == null) onYellowChanged = new ArcadeButtonEvent();
        if (onPurpleChanged == null) onPurpleChanged = new ArcadeButtonEvent();
        if (onBlueChanged == null) onBlueChanged = new ArcadeButtonEvent();
        if (onSelectChanged == null) onSelectChanged = new ArcadeButtonEvent();
    }

    private void Start()
    {
        if (Instance != this)
            return;

        if (keyboardSimulation)
        {
            Debug.Log("ARCADE: Keyboard Simulation Enabled");
        }
        else
        {
            ConnectSerial();
        }
    }

    private void Update()
    {
        if (Instance != this)
            return;

        if (keyboardSimulation)
            ReadKeyboardSimulation();

        ProcessIncomingMessages();
    }

    // ---------------------------------------------------------
    // KEYBOARD SIMULATION
    // ---------------------------------------------------------

    private void ReadKeyboardSimulation()
    {
        CheckKey(redKey, 0);
        CheckKey(yellowKey, 1);
        CheckKey(purpleKey, 2);
        CheckKey(blueKey, 3);
        CheckKey(selectKey, 4);
    }

    private void CheckKey(KeyCode key, int index)
    {
        if (Input.GetKeyDown(key))
            SetButtonState(index, true);

        if (Input.GetKeyUp(key))
            SetButtonState(index, false);
    }

    // ---------------------------------------------------------
    // SERIAL CONNECTION
    // ---------------------------------------------------------

    private void ConnectSerial()
    {
        try
        {
            // Detectar automáticamente el puerto COM.
            string[] ports = SerialPort.GetPortNames();

            if (ports.Length == 0)
            {
                Debug.LogError(
                    "ARCADE: No se encontraron puertos disponibles."
                );
                return;
            }

            portName = ports[0];

            serialPort = new SerialPort(
                portName,
                baudRate,
                Parity.None,
                8,
                StopBits.One
            );

            serialPort.ReadTimeout = 100;
            serialPort.NewLine = "\n";
            serialPort.DtrEnable = true;
            serialPort.Open();

            keepReading = true;
            serialThread = new Thread(ReadSerialLoop)
            {
                IsBackground = true,
                Name = "ArcadeSerialReader"
            };
            serialThread.Start();

            Debug.Log("ARCADE: Connected to " + portName);
        }
        catch (Exception e)
        {
            Debug.LogError(
                "ARCADE: Serial connection failed: " + e.Message
            );
            DisconnectSerial();
        }
    }

    private void ReadSerialLoop()
    {
        SerialPort currentPort = serialPort;

        while (keepReading && currentPort != null)
        {
            try
            {
                string message = currentPort.ReadLine();
                incomingLines.Enqueue(message.Trim());
            }
            catch (TimeoutException)
            {
                // No hay un mensaje nuevo; continuar leyendo.
            }
            catch (Exception e)
            {
                if (keepReading)
                    incomingLines.Enqueue("!ERROR:" + e.Message);

                break;
            }
        }
    }

    // ---------------------------------------------------------
    // MESSAGE PROCESSING
    // ---------------------------------------------------------

    private void ProcessIncomingMessages()
    {
        while (incomingLines.TryDequeue(out string message))
        {
            if (string.IsNullOrEmpty(message))
                continue;

            if (message == "READY")
            {
                Debug.Log("ARCADE: Arduino Ready");
                continue;
            }

            if (message.StartsWith("!ERROR:"))
            {
                Debug.LogError(message);
                continue;
            }

            ParseButtonMessage(message);
        }
    }

    private void ParseButtonMessage(string message)
    {
        // Formato esperado: B1:1 hasta B5:0.
        if (
            message.Length != 4 ||
            message[0] != 'B' ||
            message[1] < '1' ||
            message[1] > '5' ||
            message[2] != ':' ||
            (message[3] != '0' && message[3] != '1')
        )
        {
            Debug.LogWarning("ARCADE: Invalid message: " + message);
            return;
        }

        int buttonIndex = message[1] - '1';
        bool isPressed = message[3] == '1';
        SetButtonState(buttonIndex, isPressed);
    }

    // ---------------------------------------------------------
    // BUTTON STATES AND EVENTS
    // ---------------------------------------------------------

    private void SetButtonState(int index, bool isPressed)
    {
        if (index < 0 || index >= ButtonCount)
            return;

        // Ignorar estados repetidos.
        if (buttonStates[index] == isPressed)
            return;

        buttonStates[index] = isPressed;

        Debug.Log(
            "ARCADE: " + ButtonNames[index] +
            (isPressed ? " PRESSED" : " RELEASED")
        );

        switch (index)
        {
            case 0: onRedChanged.Invoke(isPressed); break;
            case 1: onYellowChanged.Invoke(isPressed); break;
            case 2: onPurpleChanged.Invoke(isPressed); break;
            case 3: onBlueChanged.Invoke(isPressed); break;
            case 4: onSelectChanged.Invoke(isPressed); break;
        }
    }

    // ---------------------------------------------------------
    // CLEANUP
    // ---------------------------------------------------------

    private void OnApplicationQuit()
    {
        if (Instance == this)
            DisconnectSerial();
    }

    private void OnDestroy()
    {
        // Una instancia duplicada no debe cerrar el puerto de la principal.
        if (Instance != this)
            return;

        DisconnectSerial();
        Instance = null;
    }

    private void DisconnectSerial()
    {
        keepReading = false;

        if (serialPort != null)
        {
            try
            {
                if (serialPort.IsOpen)
                    serialPort.Close();

                serialPort.Dispose();
            }
            catch (Exception e)
            {
                Debug.LogWarning(
                    "ARCADE: Error closing port: " + e.Message
                );
            }

            serialPort = null;
        }

        if (
            serialThread != null &&
            serialThread.IsAlive &&
            serialThread != Thread.CurrentThread
        )
        {
            serialThread.Join(250);
        }

        serialThread = null;
    }
}