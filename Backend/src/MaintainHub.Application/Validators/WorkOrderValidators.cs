using FluentValidation;
using MaintainHub.Application.DTOs.WorkOrders;

namespace MaintainHub.Application.Validators;

public class CreateWorkOrderRequestValidator : AbstractValidator<CreateWorkOrderRequest>
{
    public CreateWorkOrderRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AssetId).GreaterThan(0);
    }
}

public class CreatePublicWorkOrderRequestValidator : AbstractValidator<CreatePublicWorkOrderRequest>
{
    public CreatePublicWorkOrderRequestValidator()
    {
        RuleFor(x => x.AssetQrToken).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.ReporterName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ReporterContact).NotEmpty().MaximumLength(150);
    }
}

public class RejectWorkOrderRequestValidator : AbstractValidator<RejectWorkOrderRequest>
{
    public RejectWorkOrderRequestValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public class AddWorkOrderCommentRequestValidator : AbstractValidator<AddWorkOrderCommentRequest>
{
    public AddWorkOrderCommentRequestValidator()
    {
        RuleFor(x => x.Body).NotEmpty().MaximumLength(2000);
    }
}
