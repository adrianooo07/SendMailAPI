
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SendMailAPI.Models;
using SendMailAPI.Services;
using SendMailAPI.Services.Interfaces;

namespace SendMailAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<ISend, Send>();
            builder.Services.AddScoped<ISaveMail, SaveMail>();

            builder.Services.AddDbContext<SendmailContext>(options =>
                options.UseMySQL(
                    builder.Configuration.GetConnectionString("MySQL")!
                )
            );

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
