using System.Text;
using LogDashboard;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Restaurant.System.Data;
using Restaurant.System.Data.Extensions;
using Restaurant.System.Services.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Asp.Versioning;

var environmentName =
    Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
    ?? Environments.Production;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    EnvironmentName = environmentName
});

// Decide which connection to use
string connStr;

if (builder.Environment.IsDevelopment())
{
    // Codespaces / local dev → use SharedPooler
    connStr = builder.Configuration.GetConnectionString("DevelopmentConnection");
}
else
{
    // Production → use DirectIPv6
    connStr = builder.Configuration.GetConnectionString("DefaultConnection");
}

if (string.IsNullOrWhiteSpace(connStr))
{
    throw new InvalidOperationException("PostgreSQL connection string not found in environment variables.");
}

if (!connStr.Contains("Ssl Mode", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("Connection string must explicitly include SSL Mode.");
}

builder.Services.AddHealthChecks()
    .AddNpgSql(
        connStr,
        name: "PostgreSQL",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: ["db", "postgres"])
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

// var url = builder.Configuration["Supabase:Url"];
// var key = builder.Configuration["Supabase:ServiceRoleKey"];

// if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
// {
//     throw new InvalidOperationException("Supabase URL or Key is missing from Configuration.");
// }

// var options = new SupabaseOptions
// {
//     AutoRefreshToken = true,
//     AutoConnectRealtime = true
// };

// builder.Services.AddSingleton(provider => new Supabase.Client(url, key, options));

// Console.WriteLine($"Key loaded: {!string.IsNullOrEmpty(key)}");

// builder.Services.AddHealthChecks().AddCheck<SupabaseHealthCheck>("Supabase");

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });

    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy.WithOrigins(
            [
                "https://leezx24.github.io",
                "https://restaurant-system-web-dev.onrender.com",
                "https://restaurant-system-web-beta.onrender.com",
                "https://restaurant-system-web-4ji2.onrender.com",
                "https://stunning-goggles-x5xpp47x6jqrc654q-4200.app.github.dev", //temp use
                "http://localhost:4200", //temp use
                "http://localhost:4201" //temp use
            ])
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddControllers(options =>
    {
        options.Conventions.Add(new ApiRouteConvention());
    })
    .AddApplicationPart(
        typeof(Restaurant.System.Controllers.Controllers.Auth.AuthController).Assembly
    )
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;

    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-API-Version")
    );
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
})
.AddMvc();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title="Restaurant System API",
        Version="v1"
    });
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? throw new Exception("JWT key missing"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.IncludeErrorDetails = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine(
                $"JWT AUTHENTICATION FAILED: {context.Exception}"
            );

            return Task.CompletedTask;
        },

        OnChallenge = context =>
        {
            Console.WriteLine(
                $"JWT CHALLENGE: {context.Error} - {context.ErrorDescription}"
            );

            return Task.CompletedTask;
        }
    };
});

// .AddGoogle(options =>
// {
//     // Google configuration options
// })
// .AddFacebook(options =>
// {
//     // Facebook configuration options
// })
// .AddMicrosoftAccount(options =>
// {
//     // Microsoft Account configuration options
// })
// .AddTwitter(options =>
// {
//     // Twitter configuration options
// });



// builder.Services.AddAuthorization(options =>
// {
//     options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
// });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connStr,
        b => b.MigrationsAssembly("Restaurant.System.Data")
        .EnableRetryOnFailure()
    )
);

builder.Services.AddDataDependencies();
builder.Services.AddServiceDependencies();

builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(
            new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")))
        .SetApplicationName("Restaurant.System");

builder.Services.AddSignalR();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;
});

var passkeySettings = builder.Configuration
    .GetSection("Passkeys");

var rpId = passkeySettings["RPID"];
var rpName = passkeySettings["RPName"];

var origins = passkeySettings
    .GetSection("Origins")
    .Get<HashSet<string>>();

if (string.IsNullOrWhiteSpace(rpId))
{
    throw new InvalidOperationException(
        "Passkeys:RPID is missing.");
}

if (string.IsNullOrWhiteSpace(rpName))
{
    throw new InvalidOperationException(
        "Passkeys:RPName is missing.");
}

if (origins is null || origins.Count == 0)
{
    throw new InvalidOperationException(
        "Passkeys:Origins must contain at least one origin.");
}

builder.Services.AddFido2(options =>
{
    options.RPID = rpId;
    options.RPName = rpName;
    options.Origins = origins;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Restaurant System API v1");
    });
}

app.MapHealthChecks("/api/ishealthy", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        // This picks up the "Supabase is reachable via API" message
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            details = report.Entries.Select(e => new
            {
                service = e.Key,
                state = e.Value.Status.ToString(),
                message = e.Value.Description // <--- This is where your message lives!
            })
        });

        await context.Response.WriteAsync(result);
    }
});

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentPolicy");
}
else
{
    app.UseCors("ProductionPolicy");
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

foreach (var endpoint in app.Services
    .GetRequiredService<EndpointDataSource>()
    .Endpoints)
{
    Console.WriteLine($"ENDPOINT: {endpoint.DisplayName}");
}

app.MapHub<LogHub>("/logsHub");
var hubContext = app.Services.GetRequiredService<IHubContext<LogHub>>();
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();

loggerFactory.AddProvider(new SignalRLoggerProvider(hubContext));

if (app.Environment.IsDevelopment())
{
    app.MapGet("/", async context =>
    {
        var html = """
            <!DOCTYPE html>
            <html>
            <head>
                <title>Live Logs</title>
                <script src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/7.0.5/signalr.min.js"></script>
            </head>
            <body style="background:black;color:lime;font-family:monospace;">
                <h3>Live Logs</h3>
                <pre id="logs"></pre>

                <script>
                    const connection = new signalR.HubConnectionBuilder()
                        .withUrl("/logsHub")
                        .build();

                    connection.on("ReceiveLog", message => {
                        const logs = document.getElementById("logs");
                        logs.textContent += message + "\n";
                        window.scrollTo(0, document.body.scrollHeight);
                    });

                    connection.start();
                </script>
            </body>
            </html>
            """;

        context.Response.ContentType = "text/html";
        await context.Response.WriteAsync(html);
    });
}
else
{
    app.MapGet("/", () => Results.Text("API running"));
}

app.Run();
