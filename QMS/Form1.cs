using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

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
                MessageBox.Show("Could not create ticket.");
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

            MessageBox.Show("Ticket created: output.pdf");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            if (button != null)
                button.Enabled = true;
        }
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
                throw new Exception("Server is down or not found after 5 seconds.");

            _serverUri = newServerUri;
            _httpClient.BaseAddress = new Uri(_serverUri);

            return await _ticketService.GenerateTicketImageAsync();
        }
    }
}