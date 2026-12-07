using MaintainHub.Application.DTOs.AssetCategories;
using MaintainHub.Application.Interfaces;
using MaintainHub.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/asset-categories")]
[Authorize]
public class AssetCategoriesController : ControllerBase
{
    private readonly IAssetCategoryService _categoryService;

    public AssetCategoriesController(IAssetCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => (await _categoryService.GetAllAsync(ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Create(CreateAssetCategoryRequest request, CancellationToken ct) =>
        (await _categoryService.CreateAsync(request, ct)).ToActionResult();

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Update(int id, UpdateAssetCategoryRequest request, CancellationToken ct) =>
        (await _categoryService.UpdateAsync(id, request, ct)).ToActionResult();

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        (await _categoryService.DeleteAsync(id, ct)).ToActionResult();
}
