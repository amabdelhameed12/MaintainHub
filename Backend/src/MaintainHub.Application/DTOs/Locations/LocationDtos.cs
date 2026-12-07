namespace MaintainHub.Application.DTOs.Locations;

public record LocationDto(int Id, string Name, string? Floor, int SiteId, string SiteName, int AssetCount);

public record CreateLocationRequest(string Name, string? Floor, int SiteId);

public record UpdateLocationRequest(string Name, string? Floor, int SiteId);
