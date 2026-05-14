using SurveyBasket.API.Abstractions.Consts;

namespace SurveyBasket.API.Persistence.EntitiesConfiguration;

public class UserRoleConfiguration:IEntityTypeConfiguration<IdentityUserRole<string>>
    {
    public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
         // Default Data
         builder.HasData(new IdentityUserRole<string>
             {
             UserId = DefaultUsers.Admin.Id,
             RoleId = DefaultRoles.Admin.Id
             });
        }
    }
