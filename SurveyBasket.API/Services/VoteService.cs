namespace SurveyBasket.API.Services;

public class VoteService(ApplicationDbContext context):IVoteService
    {
    private readonly ApplicationDbContext _context = context;

    public async Task<Result> AddAsync(int pollId,string userId,VoteRequest request,CancellationToken cancellationToken = default)
        {
        var isVoted = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.userId == userId,cancellationToken);
        if(isVoted)
            return Result.Failure(VoteErrors.DuplicatedVote);

        var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow),cancellationToken);

        if(!pollIsExist)
            return Result.Failure(PollErrors.PollNotFound);

        var availableQuestionIds = await _context.Questions.
            Where(x => x.PollId == pollId && x.IsActive).
            Select(x => x.Id).ToListAsync(cancellationToken);

        if(!request.Answers.Select(x => x.QuestionId).SequenceEqual(availableQuestionIds))
            return Result.Failure(VoteErrors.InvalidQuestions);

        var vote = new Vote
            {
            PollId = pollId,
            userId = userId,
            VoteAnswers = request.Answers.Adapt<IEnumerable<VoteAnswer>>().ToList(),
            };

        await _context.Votes.AddAsync(vote,cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
        }
    }
