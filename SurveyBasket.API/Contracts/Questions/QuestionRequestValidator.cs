namespace SurveyBasket.API.Contracts.Questions;

public class QuestionRequestValidator : AbstractValidator<QuestionRequest>
    {
    public QuestionRequestValidator()
        {
        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.Answers)
            .NotNull();

        RuleFor(x => x.Answers)
            .NotNull()
            .Must(answers => answers.Count > 1)
            .WithMessage("At least two answers are required.")
            .When(x => x.Answers != null);

        RuleFor(x => x.Answers)
            .NotNull()
            .Must(answers => answers.Distinct().Count() == answers.Count)
            .WithMessage("U can not add duplicated answers for the same questions")
             .When(x => x.Answers != null);
        }
    }
