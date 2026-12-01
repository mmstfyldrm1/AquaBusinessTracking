using AquaBusinessTrackingWebApi.Containers;
using AquaBusinessTrackingWebApi.Services;
using BusinessLayer.Abstract;
using BusinessLayer.Abstract.MailService.@abstract;
using BusinessLayer.Abstract.MailService.concrete;
using BusinessLayer.Abstract.MailService.settings;
using BusinessLayer.Concrete;
using BusinessLayer.Email;
using BusinessLayer.Reports;
using BusinessLayer.Reports.@abstract;
using BusinessLayer.Reports.concrete;
using BusinessLayer.ScheduledTasks.Abstract;
using BusinessLayer.ScheduledTasks.Concrete;
using DataAccsessLayer;
using DataAccsessLayer.Seed;
using EntityLayer.Concrete;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Text;

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHangfire(configuration =>
{
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(
            builder.Configuration.GetConnectionString("HangfireConnection"),
            new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.FromSeconds(15),
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            });
});
builder.Services.AddScoped<IPdfReportService, PdfReportService>();
builder.Services.AddScoped<IReportEmailService, ReportEmailService>();
builder.Services.AddScoped<IReportEmailJob, ReportEmailJob>();



builder.Services.AddHangfireServer();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProcessId()
    .WriteTo.Console()


    // API Loglarý
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(x =>

        !x.Properties.ContainsKey("SourceContext") ||
            !x.Properties["SourceContext"]
            .ToString()
            .Contains("OpcUaPlcReader"))
        .WriteTo.File(
            "Logs/Api/api-.txt",
            rollingInterval: RollingInterval.Day)

        .WriteTo.MSSqlServer(
            connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
            sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
            {
                TableName = "ApiLogs",
                AutoCreateSqlTable = true
            })
    )


    // PLC Loglarý
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(x =>
            x.Properties.ContainsKey("SourceContext") &&
            x.Properties["SourceContext"]
            .ToString()
            .Contains("OpcUaPlcReader"))
        .WriteTo.File(
            "Logs/Plc/plc-.txt",
            rollingInterval: RollingInterval.Day)

        .WriteTo.MSSqlServer(
            connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
            sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
            {
                TableName = "PlcLogs",
                AutoCreateSqlTable = true
            })
    )


    // Error Loglarý
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(x =>
            x.Level == LogEventLevel.Error ||
            x.Level == LogEventLevel.Fatal)

        .WriteTo.File(
            "Logs/Error/error-.txt",
            rollingInterval: RollingInterval.Day)

        .WriteTo.MSSqlServer(
            connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
            sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
            {
                TableName = "ErrorLogs",
                AutoCreateSqlTable = true
            })
    )


    .CreateLogger();


builder.Host.UseSerilog();



// Add services to the container.
builder.Services.AddScoped<
    IEmailReportRecipientService,
    EmailReportRecipientManager>();
builder.Services.AddControllers();
builder.Services.ContainerDependencies();
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddDbContext<AquaBusinessTrackingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IReportFileService, ReportFileService>();

builder.Services.AddIdentity<DB_AppUser, DB_AppRole>()
    .AddEntityFrameworkStores<AquaBusinessTrackingContext>()
    .AddDefaultTokenProviders();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        x => x.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// JWT (tek blok - hem TokenValidationParameters hem Events burada)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/messageHub") || path.StartsWithSegments("/notificationHub"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

// Swagger JWT
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"C:\AquaAPI\DataProtection-Keys"))
    .SetApplicationName("AquaBusinessTracking");

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AquaBusinessTrackingContext>();

    await PermissionSeed.SeedAsync(context);

    if (!context.Db_Permission.Any())
    {
        await PermissionSeed.SeedAsync(context);
    }

    // Hangfire recurring job
    var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    RecurringJob.AddOrUpdate<IReportEmailJob>(
     "daily-machine-report",
     job => job.SendDailyMachineReportAsync(),
     "0 9 * * *",
     new RecurringJobOptions
     {
         TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
             "Turkey Standard Time")
     });

    RecurringJob.AddOrUpdate<IReportEmailJob>(
    "daily-sales-scale-report",
    job => job.SendDailySalesScaleReportAsync(),
    "30 9 * * *",
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
            "Turkey Standard Time")
    });
}




app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    c.RoutePrefix = "swagger";
});

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
});

app.UseMiddleware<ExceptionMiddleware>();

app.MapHub<PlcHub>("/hubs/plc");
app.MapHub<MessageHub>("/messageHub");
app.MapHub<NotificationHub>("/notificationHub");

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseCors("AllowAll");
app.UseAuthorization();
var hangfireAllowedIps = builder.Configuration
    .GetSection("Hangfire:AllowedIps")
    .Get<string[]>() ?? Array.Empty<string>();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAdminFilter(hangfireAllowedIps) },
    DashboardTitle = "Aqua MES Jobs"
});

app.MapControllers();

app.Run();