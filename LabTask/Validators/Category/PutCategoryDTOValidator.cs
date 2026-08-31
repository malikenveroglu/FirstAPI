using FluentValidation;
using FirstApi.DTOs.Categories;

namespace FirstApi.Validators.Category
{
    public class PutCategoryDTOValidator : AbstractValidator<PutCategoryDTO>
    {
        public PutCategoryDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(100).WithMessage("Category name must not exceed 100 characters.")
            .Matches(@"^[A-Za-zƏəÜüÖöĞğÇçŞşİıI][A-Za-zƏəÜüÖöĞğÇçŞşİıI ]*[A-Za-zƏəÜüÖöĞğÇçŞşİıI]$")
                    .WithMessage("Category name can only contain letters and single spaces between words.");
        }
    }
}