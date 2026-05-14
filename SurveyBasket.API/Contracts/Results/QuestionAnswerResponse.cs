namespace SurveyBasket.API.Contracts.Results;

public record QuestionAnswerResponse(
    string QuestionContent,
    string AnswerContent
    );