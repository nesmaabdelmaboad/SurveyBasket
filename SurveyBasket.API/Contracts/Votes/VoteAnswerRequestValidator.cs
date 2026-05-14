namespace SurveyBasket.API.Contracts.Votes;

public class VoteAnswerRequestValidator:AbstractValidator<VoteAnswerRequest>
    {
    public VoteAnswerRequestValidator()
        {
            RuleFor(x => x.QuestionId)
            .GreaterThan(0);
        }
    }
