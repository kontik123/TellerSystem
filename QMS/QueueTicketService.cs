using System.Drawing;
using System.Drawing.Imaging;

namespace QMS;

public class QueueTicketService
{
    private readonly HttpClient _httpClient;

    public QueueTicketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Server-ээс хүлээж буй харилцагчийн тоог татна.
    /// Алдаа гарвал null буцаана.
    /// </summary>
    public async Task<int?> GetWaitingCountAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("/customer/queue/count");

            if (int.TryParse(response, out int count))
                return count;

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<byte[]?> GenerateTicketImageAsync()
    {
        var response = await _httpClient.GetStringAsync("/customer/queue");

        if (!byte.TryParse(response, out byte value))
            return null;

        using var image = new Bitmap(200, 100);

        using (var graphics = Graphics.FromImage(image))
        {
            graphics.Clear(Color.White);

            using var font = new Font("Arial", 48, FontStyle.Bold);

            var textSize = graphics.MeasureString(value.ToString(), font);

            var position = new PointF(
                (image.Width - textSize.Width) / 2,
                (image.Height - textSize.Height) / 2
            );

            graphics.DrawString(value.ToString(), font, Brushes.Black, position);
        }

        using var ms = new MemoryStream();

        image.Save(ms, ImageFormat.Png);

        return ms.ToArray();
    }
}