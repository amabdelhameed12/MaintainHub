using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.AssetCategories;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Application.Services;

public class AssetCategoryService : IAssetCategoryService
{
    private readonly IRepository<AssetCategory> _categories;
    private readonly IRepository<Asset> _assets;
    private readonly IUnitOfWork _unitOfWork;

    public AssetCategoryService(IRepository<AssetCategory> categories, IRepository<Asset> assets, IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _assets = assets;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<AssetCategoryDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var categories = await _categories.GetAllAsync(ct);
        var result = new List<AssetCategoryDto>();
        foreach (var category in categories)
        {
            var count = await _assets.CountAsync(a => a.AssetCategoryId == category.Id, ct);
            result.Add(new AssetCategoryDto(category.Id, category.Name, count));
        }

        return Result<List<AssetCategoryDto>>.Success(result);
    }

    public async Task<Result<AssetCategoryDto>> CreateAsync(CreateAssetCategoryRequest request, CancellationToken ct = default)
    {
        var category = new AssetCategory { Name = request.Name.Trim() };
        _categories.Add(category);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result<AssetCategoryDto>.Success(new AssetCategoryDto(category.Id, category.Name, 0));
    }

    public async Task<Result<AssetCategoryDto>> UpdateAsync(int id, UpdateAssetCategoryRequest request, CancellationToken ct = default)
    {
        var category = await _categories.GetByIdAsync(id, ct);
        if (category is null)
            return Result<AssetCategoryDto>.Failure("Category not found.");

        category.Name = request.Name.Trim();
        _categories.Update(category);
        await _unitOfWork.SaveChangesAsync(ct);

        var count = await _assets.CountAsync(a => a.AssetCategoryId == id, ct);
        return Result<AssetCategoryDto>.Success(new AssetCategoryDto(category.Id, category.Name, count));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await _categories.GetByIdAsync(id, ct);
        if (category is null)
            return Result.Failure("Category not found.");

        if (await _assets.AnyAsync(a => a.AssetCategoryId == id, ct))
            return Result.Failure("Cannot delete a category that still has assets.");

        _categories.Remove(category);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
