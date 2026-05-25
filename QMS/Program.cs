namespace QMS;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        string? serverUri = await UDPClient.SearchForServer(
            timeoutMs: 5000
        );

        if (serverUri == null)
        {
            MessageBox.Show(
                "Server not found. Please start the server and try again.",
                "QMS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            return;
        }

        Application.Run(new Form1(serverUri));
    }
}