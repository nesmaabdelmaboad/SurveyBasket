namespace SurveyBasket.API.Entities;

public class Vote
    {
    public int Id { get; set; }
    public int PollId { get; set; }
    public string userId { get; set; } = string.Empty;
    public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;
    public Poll Poll { get; set; } = default!;
    public ApplicationUser User { get; set; } = default!;
    public ICollection<VoteAnswer> VoteAnswers { get; set; } = [];
    }
