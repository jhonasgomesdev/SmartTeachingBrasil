using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Data.Seed;
using Server.Mapper;
using Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        opt.JsonSerializerOptions.MaxDepth = 64;
    });

builder.Services.AddHttpClient<PredictionService>(client => {
    client.BaseAddress = new Uri("http://localhost:8001");
});

builder.Services.AddDbContext<OlapDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("OlapConnection")));


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<IOlapDbContext>(provider => provider.GetRequiredService<OlapDbContext>());

builder.Services.AddScoped<IRecomendacaoService, RecomendacaoService>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        context.Database.Migrate();

        await SeedQuestionarios.SeedAsync(context);
        await SeedData.Initialize(context);
        await SeedBalanceadaMBTI.ApplyAsync(context);

        logger.LogInformation("Banco de dados criado com sucesso!");
    }
    catch (Exception ex)
    {
        logger.LogInformation(" Erro ao criar banco: {erro}", ex.Message);
    }
}


using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.CanConnect();
        Console.WriteLine("Conexão com PostgreSQL estabelecida com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro na conexão: {ex.Message}");
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();