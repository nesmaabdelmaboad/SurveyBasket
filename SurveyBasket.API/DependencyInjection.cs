using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using SurveyBasket.API.Abstractions.Consts;
using SurveyBasket.API.Extensions;
using SurveyBasket.API.Health;
using SurveyBasket.API.Settings;
using SurveyBasket.OpenApiTransformers;
using SurveyBasket.OpenAPITransformers;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;

namespace SurveyBasket.API;

public static class DependencyInjection
    {
    public static IServiceCollection AddDependencies(this IServiceCollection services,
        IConfiguration config)
        {
        services.AddControllers();

        services.AddHybridCache();

        services.AddAuthConfig(config);

        var connectionString = config.GetConnectionString("DefaultConnection") ??
       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));


        services
           .AddMapsterConfig().
           AddFluentValidationConfig();


        services.AddScoped<IAuthService,AuthService>();
        services.AddScoped<IEmailSender,EmailService>();
        services.AddScoped<IPollService,PollService>();
        services.AddScoped<IQuestionService,QuestionService>();
        services.AddScoped<IVoteService,VoteService>();
        services.AddScoped<IResultService,ResultService>();
        services.AddScoped<INotificationService,NotificationService>();
        services.AddScoped<IUserService,UserService>();
        services.AddScoped<IRoleService,RoleService>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddBackgroundJobsConfig(config);

        services.AddHttpContextAccessor();

        services.AddOptions<MailSettings>()
            .BindConfiguration(nameof(MailSettings))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHealthChecks()
         .AddSqlServer(name: "database",connectionString: connectionString!)
            .AddHangfire(Options => { Options.MinimumAvailableServers = 1; })
            .AddCheck<MailProviderHealthCheck>(name: "mail service");

        services.AddRateLimiterConfig();

        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1.0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;

            options.ApiVersionReader = new HeaderApiVersionReader("x-api-version");


        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });


        services
            .AddEndpointsApiExplorer()
            .AddOpenApiServices();

        return services;
        }

    private static IServiceCollection AddOpenApiServices(this IServiceCollection services)
        {
        var serviceProvider = services.BuildServiceProvider();
        var apiVersionDescriptionProvider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach(var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
            {
            services.AddOpenApi(description.GroupName,options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                options.AddDocumentTransformer(new ApiVersioningTransformer(description));
            });
            }

        return services;
        }

    private static IServiceCollection AddMapsterConfig(this IServiceCollection services)
        {
        var mappingConfig = TypeAdapterConfig.GlobalSettings;
        mappingConfig.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton<IMapper>(new Mapper(mappingConfig));

        return services;
        }

    private static IServiceCollection AddFluentValidationConfig(this IServiceCollection services)
        {
        services.AddFluentValidationAutoValidation()
        .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
        }


    private static IServiceCollection AddAuthConfig(this IServiceCollection services,
        IConfiguration config)
        {
        services.AddIdentity<ApplicationUser,ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddTransient<IAuthorizationHandler,PermissionAuthorizationHandler>();
        services.AddTransient<IAuthorizationPolicyProvider,PermissionAuthorizationPolicyProvider>();

        services.AddSingleton<IJWTProvider,JWTProvider>();

        services.AddOptions<JwtOptions>()
             .BindConfiguration(JwtOptions.SectionName)
             .ValidateDataAnnotations();


        var jwtSettings = config.GetSection(JwtOptions.SectionName).Get<JwtOptions>();


        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            o.SaveToken = true;
            o.TokenValidationParameters = new TokenValidationParameters
                {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                ValidIssuer = jwtSettings?.Issuer,
                ValidAudience = jwtSettings?.Audience
                };
        });

        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 8;
            options.SignIn.RequireConfirmedEmail = true;
            options.User.RequireUniqueEmail = true;
        });

        services.AddAuthorization(o =>
        {
            o.AddPolicy("ApiAdminPolicy",b => b.RequireRole(DefaultRoles.Admin.Name));
        });

        return services;
        }

    private static IServiceCollection AddBackgroundJobsConfig(this IServiceCollection services,
        IConfiguration configuration)
        {
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));

        services.AddHangfireServer();

        return services;
        }

    private static IServiceCollection AddRateLimiterConfig(this IServiceCollection services)
        {
        services.AddRateLimiter(rateLimiterOptions =>
        {
            rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            rateLimiterOptions.AddPolicy(RateLimiters.IpLimiter,httpContent =>
                 RateLimitPartition.GetFixedWindowLimiter(
                 partitionKey: httpContent.Connection.RemoteIpAddress?.ToString(),
                 factory: _ => new FixedWindowRateLimiterOptions
                     {
                     PermitLimit = 2,
                     Window = TimeSpan.FromSeconds(6000)
                     }
                )
               );

            rateLimiterOptions.AddPolicy(RateLimiters.UserLimiter,httpContent =>
                 RateLimitPartition.GetFixedWindowLimiter(
                 partitionKey: httpContent.User.GetUserId, // we added it 
                 factory: _ => new FixedWindowRateLimiterOptions
                     {
                     PermitLimit = 2,
                     Window = TimeSpan.FromSeconds(6000)
                     }
                )
               );

            rateLimiterOptions.AddConcurrencyLimiter(RateLimiters.Concurrency,options =>
            {
                options.PermitLimit = 10000;
                options.QueueLimit = 100;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            });

        });
        return services;
        }

    }
