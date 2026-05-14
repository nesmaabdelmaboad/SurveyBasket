namespace SurveyBasket.API.Errors;

public record VoteErrors
    {
    public static readonly Error InvalidQuestions =
        new("Vote.InvalidQuestions","Invalid questions",StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedVote=
        new("Vote.DuplicatedVote","This user has already voted before for this poll",StatusCodes.Status409Conflict);

    }
