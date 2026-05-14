namespace SurveyBasket.API.Errors;

public record QuestionErrors
    {
    public static readonly Error QuestionNotFound =
        new("Question.NotFound","No qestion was found with the given ID",StatusCodes.Status404NotFound);

    public static readonly Error DuplicatedQuestionContent=
        new("Question.DuplicatedContent","Another question with the same content is already exists",StatusCodes.Status409Conflict);

    }
