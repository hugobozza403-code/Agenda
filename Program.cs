using AgendaApi.Repositories;
using AgendaApi.Services;
using AgendaApi.Settings;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var pack = new ConventionPack
{
    new IgnoreExtraElementsConvention(true), // <-- IGNORA campos não mapeados ao ler
    new IgnoreIfNullConvention(true)         // <-- NÃO escreve campos nulos ao salvar
};
ConventionRegistry.Register("GlobalMongoConventions", pack, _ => true);
// bind settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

var mongoSettings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>()!;
builder.Services.Configure<MessagingGatewaySettings>(
    builder.Configuration.GetSection("MessagingGatewaySettings"));
var messagingSettings = builder.Configuration.GetSection("MessagingGatewaySettings").Get<MessagingGatewaySettings>() ?? new MessagingGatewaySettings();

// registrar repositório e service
builder.Services.AddSingleton(mongoSettings);
builder.Services.AddSingleton(messagingSettings);
builder.Services.AddSingleton<IAgendaRepository, AgendaRepository>();
builder.Services.AddSingleton<IAdministratorRepository, AdministratorRepository>();
builder.Services.AddSingleton<IBlockedPeriodRepository, BlockedPeriodRepository>();
builder.Services.AddSingleton<IHolidayRepository, HolidayRepository>();
builder.Services.AddSingleton<IProjectConfigurationRepository, ProjectConfigurationRepository>();
builder.Services.AddSingleton<INotificationRoutingRepository, NotificationRoutingRepository>();
builder.Services.AddSingleton<AgendaService>();
builder.Services.AddSingleton<AdministratorService>();
builder.Services.AddSingleton<BlockedPeriodService>();
builder.Services.AddSingleton<HolidayService>();
builder.Services.AddSingleton<ProjectConfigurationService>();
builder.Services.AddSingleton<NotificationRoutingService>();
builder.Services.AddHttpClient<MessagingGatewayClient>(client =>
{
    if (!string.IsNullOrWhiteSpace(messagingSettings.BaseUrl))
    {
        client.BaseAddress = new Uri(messagingSettings.BaseUrl);
    }
});
builder.Services.AddSingleton<ExternalNotificationService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Configurar JSON para ignorar valores nulos e padrões
builder.Services.AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault | JsonIgnoreCondition.WhenWritingNull);

// Defina a pol�tica
#if DEBUG
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy
            .WithOrigins("*") // ou "*" para testes
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
#endif


// Para Controllers - ESTA É A FORMA CORRETA
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Para Minimal APIs (se você também usar)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
BsonSerializer.RegisterSerializer(typeof(DayOfWeek), new EnumSerializer<DayOfWeek>(BsonType.String));


var app = builder.Build();


// Use a pol�tica de CORS
#if DEBUG
app.UseCors("CorsPolicy");
#endif
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

