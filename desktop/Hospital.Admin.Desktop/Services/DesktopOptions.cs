namespace Hospital.Admin.Desktop.Services;
public sealed class DesktopOptions { public string BackendBaseUrl { get; set; } = "https://localhost:7002/"; public int RequestTimeoutSeconds { get; set; } = 30; public int PageSize { get; set; } = 20; }
