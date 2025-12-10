
using Microsoft.EntityFrameworkCore;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Infrastructure.Context;
using ProductManagement.Infrastructure.Repositories;
using MediatR;
using System;

namespace ProductManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("ProductManagement");
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddDbContext<ApplicationDbContext>(option =>
            option.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            //builder.Services.AddMediatR(cfg =>
            //    cfg.RegisterServicesFromAssembly(ApplicationAssemblyReference.Assembly));
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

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
    }
}
