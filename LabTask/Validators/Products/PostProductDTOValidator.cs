using FluentValidation;

namespace FirstApi.Validators.Products
{
    public class PostProductDTOValidator : AbstractValidator<PostProductDTO>
    {
        public PostProductDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");

            RuleFor(x => x.Price)
                .InclusiveBetween(0, 100).WithMessage("Price must be between 0-100");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId must be greater than 0.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .LessThan(x => x.EndDate).WithMessage("Start date must be earlier than end date.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(x => x.StartDate).WithMessage("End date must be later than start date.");

            RuleFor(x => x.ColorIds)
                .NotNull().WithMessage("ColorIds collection cannot be null.")
                .NotEmpty().WithMessage("At least one color must be selected.");

            RuleForEach(x => x.ColorIds)
                .GreaterThan(0).WithMessage("Each ColorId must be greater than 0.");
        }
    }
}
