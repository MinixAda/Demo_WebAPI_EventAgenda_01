using Demo_WebAPI_AgendaEvent_01.Infrastructure.Database;
using Demo_WebAPI_EventAgenda_01.ApplicationCore.Interfaces;
using Demo_WebAPI_EventAgenda_01.Infrastructure.Database.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
/*Add services to the container (-> injection de dépencances)
 * Configuration de services possibles avec les méthodes suivantes : AddSingleton, AddScoped, AddTransient
 * AddSingleton : Creation d'une instance une seule fois et la garde en mémoire.
 * AddScoped :  Creation d'une instance par requête
 * AddTransient : Creation d'une instance à chaque demande 
 * AddTransient : Creation d'une instance à chaque demande*/

// DI Configurration
// Services (TODO)
//...
//- Repository
builder.Services.AddScoped<IAgendaEventRepository, AgendaEventRepository>();
//....
// Connexion string de DB Context
builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
        });
// La méthode "GetConnectionString" permet d'obtenir la connection suivante 
//  - Data Source=ICT-204-00             : Serveur de base de donnée
//  - Initial Catalog=digital_agenda_db  : La base de donnée ciblée
//  - Integrated Security=True;          : Login de connexion (Crédential de la machine - Dev only)
//  - Trust Server Certificate=True      : Validation du certificat auto-signé du serveur (Dev only)



builder.Services.AddControllers();




// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
