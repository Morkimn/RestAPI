using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using pnppklast.Data;
using pnppklast.Repositories;
using pnppklast.Service;



internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var configuration = builder.Configuration;

        builder.Services.AddControllers();          // добавл€ютс€ контроллеры


        builder.Services.AddDbContext<LibraryDbContext>(                // подключаетс€ постгрес
            options =>
            {
                options.UseNpgsql(configuration.GetConnectionString(nameof(LibraryDbContext)));
            }
            );


        builder.Services.AddScoped<IBookRepository, BooksRepository>();             // репозиторий и сервис статистики
        builder.Services.AddScoped<BookService>();



        builder.Services.AddEndpointsApiExplorer();                 //сваггер
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { 
                Title = "pnppklast API",
                Version = "v1" 
            });
        });




        var app = builder.Build();


        if (app.Environment.IsDevelopment())            // ui сваггер
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "pnppklast API v1");
                c.RoutePrefix = "swagger";
            });
        }


        app.UseAuthorization();     
        app.MapControllers();

        app.Run();
    }
}


// сваггер запускаетс€ по порту 5287, localhost:5287/swagger