namespace MaintainHub.Application.DTOs.Sites;

public record SiteDto(int Id, string Name, string? Address, int LocationCount);

public record CreateSiteRequest(string Name, string? Address);

public record UpdateSiteRequest(string Name, string? Address);
