using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using AgendaApi.Repositories;

namespace AgendaApi;

class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder();

        builder.Services.AddControllers();
        builder.Services.AddScoped<IAgendaRepository, AgendaRepository>();
       
        var app = builder.Build();

        app.MapControllers();

        app.Run();
    }
}
