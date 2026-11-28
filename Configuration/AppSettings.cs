namespace HubLink.Configuration;

public class AppSettings
{
    public string BaseUrl { get; set; } = "http://127.0.0.1:5080";
    public string BranchCode { get; set; } = "BR-001";
    public string ShipmentsPath { get; set; } = "/api/shipments";
    public string ExtraQuery { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 8;
}
