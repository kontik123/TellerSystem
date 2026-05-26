using System.Net.Sockets;
using System.Text.Json;
using Shared;

namespace TellerDisplay;

public record DisplayConfig
{
    public int SocketPort { get; init; } = 9000;
    public byte DisplayId { get; init; } = 1;
}

public partial class Form1 : Form
{
    private TcpClient? _client;
    private DisplayConfig _displayConfig = new();
    private const byte Key1 = 0x12;
    private const byte Key2 = 0x34;
    private const byte Key3 = 0x56;

    private static readonly Color StatusSearching = Color.FromArgb(156, 163, 175);
    private static readonly Color StatusConnecting = Color.FromArgb(245, 158, 11);
    private static readonly Color StatusConnected = Color.FromArgb(16, 185, 129);
    private static readonly Color StatusError = Color.FromArgb(239, 68, 68);

    private FormBorderStyle _previousBorderStyle;
    private FormWindowState _previousWindowState;

    public Form1()
    {
        Logger.Log("Display Started");
        InitializeComponent();
        _displayConfig = LoadConfig();
        labelDisplayId.Text = $"САМБАР #{_displayConfig.DisplayId}";
        this.Load += Form1_Load;
        this.KeyDown += Form1_KeyDown;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        _ = ConnectToSocketServer();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F11)
        {
            ToggleFullScreen();
        }
        else if (e.KeyCode == Keys.Escape && FormBorderStyle == FormBorderStyle.None)
        {
            ToggleFullScreen();
        }
    }

    private void ToggleFullScreen()
    {
        if (FormBorderStyle == FormBorderStyle.None)
        {
            FormBorderStyle = _previousBorderStyle;
            WindowState = _previousWindowState;
        }
        else
        {
            _previousBorderStyle = FormBorderStyle;
            _previousWindowState = WindowState;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Normal;
            WindowState = FormWindowState.Maximized;
        }
    }

    private async Task ConnectToSocketServer()
    {
        while (true)
        {
            try
            {
                SetStatus("Сервер хайж байна...", StatusSearching);
                Logger.Log("Connecting to socket server");

                string? serverIp = await UDPClient.SearchForServerIp();
                Logger.Log($"serverip = {serverIp}");

                if (serverIp == null)
                {
                    SetStatus("Сервер олдсонгүй · дахин оролдоно...", StatusError);
                    Logger.Log("Server not found through UDP.");
                    await Task.Delay(3000);
                    continue;
                }

                SetStatus($"Холбогдож байна · {serverIp}:{_displayConfig.SocketPort}", StatusConnecting);

                using var client = new TcpClient();

                await client.ConnectAsync(
                    serverIp,
                    _displayConfig.SocketPort
                );

                _client = client;

                NetworkStream stream = client.GetStream();

                var helloPacket = new SocketPacket
                {
                    Command = SocketCommand.HELLO,
                    DisplayId = _displayConfig.DisplayId,
                    CustomerNumber = 0,
                    TellerId = 0,
                    Key1 = Key1,
                    Key2 = Key2,
                    Key3 = Key3
                };

                await stream.WriteAsync(helloPacket.ToBytes());
                await stream.FlushAsync();

                SetStatus($"Холбогдсон · {serverIp}", StatusConnected);
                Logger.Log(
                    $"Connected to server {serverIp}:{_displayConfig.SocketPort}"
                );

                while (true)
                {
                    byte[] data = await ReadExactlyAsync(
                        stream,
                        SocketPacket.Size
                    );

                    if (!SocketPacket.IsChecksumValid(data))
                        continue;

                    SocketPacket? packet = SocketPacket.FromBytes(data);

                    if (packet == null)
                        continue;

                    if (!packet.IsCommandValid())
                        continue;

                    if (packet.DisplayId != _displayConfig.DisplayId)
                        continue;

                    if (packet.Command == SocketCommand.CALL)
                    {
                        UpdateDisplay(
                            packet.TellerId,
                            packet.CustomerNumber
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus("Холболт тасарсан · дахин оролдоно...", StatusError);
                Logger.Log("Socket disconnected: " + ex.Message);
                await Task.Delay(3000);
            }
        }
    }

    private void SetStatus(string text, Color dotColor)
    {
        if (InvokeRequired)
        {
            Invoke(() => SetStatus(text, dotColor));
            return;
        }

        labelStatus.ForeColor = dotColor;
        labelStatus.Text = $"\u25CF  {text}";
    }

    private static async Task<byte[]> ReadExactlyAsync(
        NetworkStream stream,
        int size
    )
    {
        byte[] buffer = new byte[size];
        int offset = 0;

        while (offset < size)
        {
            int read = await stream.ReadAsync(
                buffer,
                offset,
                size - offset
            );

            if (read == 0)
                throw new Exception("Disconnected from server");

            offset += read;
        }

        return buffer;
    }

    private void UpdateDisplay(byte tellerId, byte customerNumber)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateDisplay(tellerId, customerNumber));
            return;
        }

        labelCustomerNumber.Text = customerNumber.ToString();
        labelTeller.Text = $"ТЕЛЛЕР #{tellerId}";
    }

    private static DisplayConfig LoadConfig()
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "display-config.json"
        );

        if (!File.Exists(path))
        {
            var defaultConfig = new DisplayConfig();

            string json = JsonSerializer.Serialize(
                defaultConfig,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(path, json);

            return defaultConfig;
        }

        string fileJson = File.ReadAllText(path);

        return JsonSerializer.Deserialize<DisplayConfig>(fileJson)
            ?? new DisplayConfig();
    }
}
