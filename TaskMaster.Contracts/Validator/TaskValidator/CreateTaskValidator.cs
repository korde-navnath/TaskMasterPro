using FluentValidation;
using TaskMaster.Contracts.Tasks;

namespace TaskMaster.Contracts.Validator.TaskValidator
{
    public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
    {
        public CreateTaskValidator() 
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

            RuleFor(x => x.ProjectId)
                .GreaterThan(0).WithMessage("ProjectId must be greater than 0.");

            RuleFor(x => x.AssignedToUserId)
                .GreaterThan(0).WithMessage("AssignedToUserId must be greater than 0.");
        }
    }
}
