using FluentValidation;
using MaintainHub.Application.DTOs.Assets;

namespace MaintainHub.Application.Validators;

public class CreateAssetRequestValidator : AbstractValidator<CreateAssetRequest>
{
    public CreateAssetRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LocationId).GreaterThan(0);
        RuleFor(x => x.AssetCategoryId).GreaterThan(0);
    }
}

public class UpdateAssetRequestValidator : AbstractValidator<UpdateAssetRequest>
{
    public UpdateAssetRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LocationId).GreaterThan(0);
        RuleFor(x => x.AssetCategoryId).GreaterThan(0);
    }
}
