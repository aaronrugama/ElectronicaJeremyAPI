using ElectronicaJeremyAPI.Contexts;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("Iniciando aplicación...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configurar Kestrel para que escuche en todas las IPs
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(7223, listenOptions => listenOptions.UseHttps());
        options.ListenAnyIP(5049);
    });


    // Add services to the container.

    builder.Services.AddControllers();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    //builder.Logging.ClearProviders();
    //builder.Host.UseNLog();

    // ***** AQUI SE AGREGA LA CONEXIÓN A POSTGRESQL *****
    builder.Services.AddDbContext<ApplicationDBContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Configurar CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAllOrigins", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    var app = builder.Build();

    //Activar CORS
    app.UseCors("AllowAllOrigins");

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception e)
{
    logger.Error(e, "La aplicación se ha detenido debido a una excepción no controlada.");
    throw;

}
finally
{
    LogManager.Shutdown();
}

