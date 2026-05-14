namespace SurveyBasket.API.Persistence.EntitiesConfiguration;


public class VoteConfiguration:IEntityTypeConfiguration<Vote>
    {
    public void Configure(EntityTypeBuilder<Vote> builder)
        {
        builder.HasIndex(x => new { x.PollId,x.userId }).IsUnique();
        }
    }