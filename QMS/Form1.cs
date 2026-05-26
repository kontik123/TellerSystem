using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Color = System.Drawing.Color;

namespace QMS;

public partial class Form1 : Form
{
    private readonly QueueTicketService _ticketService;
    private readonly HttpClient _httpClient;

    private string _serverUri;

    public Form1(string serverUri)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        InitializeComponent();

        _serverUri = serverUri;

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(_serverUri)
        };

        _ticketService = new QueueTicketService(_httpClient);

        Load += async (_, _) => await RefreshQueueInfo();
    }

    private async void PrintButton_Click(object sender, EventArgs e)
    {
        var button = sender as Button;

        if (button != null)
            button.Enabled = false;

        try
        {
            var image = await TryGenerateTicketImage();

            if (image == null)
            {
                MessageBox.Show("Дугаар үүсгэж чадсангүй.");
                return;
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A9);

                    page.Content()
                        .AlignCenter()
                        .AlignMiddle()
                        .Image(image);
                });
            });

            document.GeneratePdf("output.pdf");

            MessageBox.Show("Таны дугаар хэвлэгдлээ: output.pdf");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            if (button != null)
                button.Enabled = true;

            await RefreshQueueInfo();
        }
    }

    /// <summary>
    /// Server-ээс хүлээж буй харилцагчийн тоог татаж дэлгэцэнд харуулна.
    /// </summary>
    private async Task RefreshQueueInfo()
    {
        var count = await _ticketService.GetWaitingCountAsync();

        if (InvokeRequired)
        {
            Invoke(() => UpdateQueueInfo(count));
            return;
        }

        UpdateQueueInfo(count);
    }

    private void UpdateQueueInfo(int? count)
    {
        if (count == null)
        {
            labelQueueInfo.Text = "Серверт холбогдож чадсангүй";
            labelQueueInfo.ForeColor = Color.FromArgb(239, 68, 68);
            labelStatus.Text = "\u25CF  Холбогдсонгүй";
            labelStatus.ForeColor = Color.FromArgb(239, 68, 68);
            return;
        }

        labelQueueInfo.ForeColor = Color.FromArgb(17, 24, 39);
        labelStatus.Text = "\u25CF  Холбогдсон";
        labelStatus.ForeColor = Color.FromArgb(16, 185, 129);

        labelQueueInfo.Text = count.Value switch
        {
            0 => "Хүлээгдэж буй харилцагч байхгүй — шууд үйлчлүүлнэ үү",
            _ => $"Таны өмнө {count.Value} үйлчлүүлэгч байна"
        };
    }

    private async Task<byte[]?> TryGenerateTicketImage()
    {
        try
        {
            return await _ticketService.GenerateTicketImageAsync();
        }
        catch
        {
            string? newServerUri = await UDPClient.SearchForServer(
                timeoutMs: 5000
            );

            if (newServerUri == null)
                throw new Exception("Server олдсонгүй. Серверийг асаагаад дахин оролдоно уу.");

            _serverUri = newServerUri;
            _httpClient.BaseAddress = new Uri(_serverUri);

            return await _ticketService.GenerateTicketImageAsync();
        }
    }
}
