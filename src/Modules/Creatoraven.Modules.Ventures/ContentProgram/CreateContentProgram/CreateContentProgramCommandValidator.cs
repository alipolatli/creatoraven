using FluentValidation;

namespace Creatoraven.Modules.Ventures.ContentProgram.CreateContentProgram;

public sealed class CreateContentProgramCommandValidator
    : AbstractValidator<CreateContentProgramCommand>
{
    public CreateContentProgramCommandValidator()
    {
        RuleFor(x => x.VentureId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
