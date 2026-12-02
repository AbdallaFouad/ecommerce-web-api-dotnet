
using ECommerce.API.Extensions;
using ECommerce.Application;
using ECommerce.Infrastructure;
using ECommerce.Infrastructure.DataSeeding;
using System.Text.Json.Serialization;

namespace ECommerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            // Describe numbers as plain integer/number in the OpenAPI document
            // (the default "integer | string" type breaks Swagger UI inputs).
            builder.Services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

            //
            //
            //
            builder.Services.AddInfrastructureService(builder.Configuration);
            builder.Services.AddApplicationServices();

            var app = builder.Build();


            // Seed the database
            await app.SeedAndMigrateAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API v1"));
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            await app.RunAsync();
        }
    }
}
