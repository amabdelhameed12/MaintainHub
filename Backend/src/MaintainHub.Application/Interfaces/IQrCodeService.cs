namespace MaintainHub.Application.Interfaces;

public interface IQrCodeService
{
    // Returns a PNG image for a URL encoding the asset's public report page.
    byte[] GeneratePng(string content, int pixelsPerModule = 10);
}
