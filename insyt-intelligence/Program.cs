using Amazon.SecretsManager;
using Amazon;
using DotNetEnv;
using insyt_intelligence.Repositories.Implementation;
using insyt_intelligence.Repositories.Interfaces;
using insyt_intelligence.Services.Implementation;
using insyt_intelligence.Services.Interfaces;
using insyt_intelligence.Services.Processors;
using insyt_intelligence.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Reflection;
using insyt_intelligence.Services.Processors.Apify;
using insyt_intelligence.Services.Processors.Ebo;
using insyt_intelligence.Services.Processors.Exotel;

var builder = WebApplication.CreateBuilder(args);
var environmentName = builder.Environment.EnvironmentName.ToLower();
var secretName = $"insyt-intelligence-vault-{environmentName}";

Console.WriteLine($"Starting application in {builder.Environment.EnvironmentName} environment");
Console.WriteLine($"Loading secrets from: {secretName}");

// Create secrets manager client 
var secretsManager = new AmazonSecretsManagerClient();
var region = RegionEndpoint.GetBySystemName("ap-south-1");


// Load secrets from AWS Secrets Manager BEFORE other configuration
builder.Configuration.AddSecretsManager(
    credentials: null,
    region: RegionEndpoint.APSouth1,
    configurator: options =>
    {
        options.SecretFilter = entry => entry.Name.StartsWith(secretName);
        options.KeyGenerator = (entry, key) =>
            key.Replace($"{secretName}:", ""); // Optional: Strip prefix
    });



// Get the configuration from appsettings.json
builder.WebHost.UseSentry(options =>
{
    // Read directly from configuration
    options.Dsn = builder.Configuration["Sentry:Dsn"];
    options.TracesSampleRate = builder.Configuration.GetValue<double>("Sentry:TracesSampleRate");
    options.Debug = builder.Configuration.GetValue<bool>("Sentry:Debug");
    options.CaptureFailedRequests = true;
    options.AttachStacktrace = true;
    options.AutoSessionTracking = true;
    options.SendDefaultPii = true;
    options.IncludeActivityData = true;
});

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [Level: {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/log-.txt",
                  rollingInterval: RollingInterval.Day,
                  retainedFileCountLimit: 10,
                  outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [Machine: {MachineName}] [ThreadId: {ThreadId}] [CorrelationId: {CorrelationId}] [Level: {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "Bearer Authentication with JWT Token",
        Type = SecuritySchemeType.Http
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            new List<string>()
        }
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };
    o.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            context.Response.Headers.Add("Authentication-Failed", context.Exception.Message);
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

builder.Services.AddSingleton<IBlinkitRepository, BlinkitRepository>();
builder.Services.AddSingleton<IBlinkitService, BlinkitService>();
builder.Services.AddSingleton<SwiggyProcessor>();
builder.Services.AddSingleton<EboProcessor>();
builder.Services.AddSingleton<IVinculumService, VinculumService>();
builder.Services.AddSingleton<IGoKwikService, GoKwikService>();
builder.Services.AddSingleton<IExotelService, ExotelService>();
builder.Services.AddSingleton<ExotelProcessor>();
builder.Services.AddSingleton<IDelhiveryService, DelhiveryService>();
builder.Services.AddSingleton<IFreshDeskService, FreshDeskService>();
builder.Services.AddSingleton<FreshDeskProcessor>();
builder.Services.AddSingleton<ISwiggyService, SwiggyService>();
builder.Services.AddSingleton<IEBOService, EBOService>();
builder.Services.AddSingleton<ZeptoProcessor>();
builder.Services.AddSingleton<BlinkitProcessor>();
builder.Services.AddSingleton<IZeptoService, ZeptoService>();
builder.Services.AddSingleton<IAmazonService, AmazonService>();
builder.Services.AddSingleton<IShopifyService, ShopifyService>();
builder.Services.AddSingleton<AmazonProcessor>();
builder.Services.AddSingleton<IBigBasketService, BigBasketService>();
builder.Services.AddSingleton<BigBasketProcessor>();
builder.Services.AddSingleton<INykaaService, NykaaService>();
builder.Services.AddSingleton<NykaaProcessor>();
builder.Services.AddSingleton<IApifyServices, ApifyService>();
builder.Services.AddSingleton<ApifyProcess>();
builder.Services.AddSingleton<IGobbleCubeService, GobbleCubeService>();
builder.Services.AddSingleton<GobbleCubeProcessor>();
// Add HTTP client for WhatsApp API
builder.Services.AddHttpClient<IWhatsAppClient, WhatsAppClient>();

// Add services as singletons since we're using in-memory storage
builder.Services.AddSingleton<IWhatsAppService, WhatsAppService>();

// Add background service for message processing
builder.Services.AddHostedService<WhatsAppProcessor>();

// Add base configuration from appsettings.json
//builder.Configuration
//    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
//.AddEnvironmentVariables();
SecretsManagerUtility.Configuration = builder.Configuration;
S3Utility.Configuration = builder.Configuration;
EmailUtility.Configuration = builder.Configuration;
var app = builder.Build();
app.Urls.Add("http://0.0.0.0:5105");
Env.Load();

app.Use(async (context, next) =>
{
    string requestOrigin;
    string user;

    // Detect the Origin
    if (context.Request.Headers.TryGetValue("X-Origin", out var originHeader))
    {
        requestOrigin = originHeader.ToString();
    }
    else if (context.Request.Path.StartsWithSegments("/swagger") ||
             context.Request.Headers["Referer"].ToString().Contains("/swagger", StringComparison.OrdinalIgnoreCase))
    {
        requestOrigin = "Swagger";
    }
    else
    {
        requestOrigin = "Console";
    }

    // Detect the User
    if (context.Request.Headers.TryGetValue("X-User", out var userHeader))
    {
        user = userHeader.ToString();
    }
    else
    {
        user = "developer";
    }

    // Push properties to LogContext
    using (Serilog.Context.LogContext.PushProperty("RequestOrigin", requestOrigin))
    using (Serilog.Context.LogContext.PushProperty("User", user))
    {
        await next.Invoke();
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");

    var environment = app.Environment.EnvironmentName;

    bool isDevelopment = environment == "Development";

    // change this to false - if want to check without autofill of token.
    // else change to true - if want to autofill token.
    bool prefillToken = true;

    if (isDevelopment && prefillToken)
    {
        // Fetch token from secret manager.
        var secrets = SecretsManagerUtility.GetSecrets("insyt-automation-secret");
        string token = secrets["swagger-jwt-auth-token"];
        // Properly escape the token by using JSON serialization.
        string escapedToken = System.Text.Json.JsonSerializer.Serialize(token).Trim('"');

        // Use string interpolation to insert the escaped token
        options.UseRequestInterceptor($"function(request) {{ request.headers['Authorization'] = 'Bearer {escapedToken}'; return request; }}");
    }
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
