using Quartz;
using IPGeolocation.Client;
using IPGeolocation.Extensions;
using Sortech_Assignment.Repositories;
using Sortech_Assignment.Services;
using System.Threading.Tasks;

namespace Sortech_Assignment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddSingleton<IRepository,Repository>();
            builder.Services.AddScoped<IService, Service>();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient("Ip", client =>

                client.BaseAddress = new Uri(builder.Configuration["IpUrl"])
            );
            builder.Services.AddQuartz(op =>
            {
                op.UseMicrosoftDependencyInjectionJobFactory();
                var jobkey=JobKey.Create(nameof(Back));
                op.AddJob<Back>(jobkey)
                .AddTrigger(t =>
                    t.ForJob(jobkey)
                    .WithSimpleSchedule(s => s.WithIntervalInMinutes(1).RepeatForever()));
            });
            builder.Services.AddQuartzHostedService();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
