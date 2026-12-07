namespace MaintainHub.Application.DTOs.AssetCategories;

public record AssetCategoryDto(int Id, string Name, int AssetCount);

public record CreateAssetCategoryRequest(string Name);

public record UpdateAssetCategoryRequest(string Name);
