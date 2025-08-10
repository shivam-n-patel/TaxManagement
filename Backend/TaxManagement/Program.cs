using Microsoft.EntityFrameworkCore;
using TaxManagement.BusinessLayer.Interfaces;
using TaxManagement.BusinessLayer.Mappings;
using TaxManagement.BusinessLayer.Services;
using TaxManagement.DataLayer.Interfaces;
using TaxManagement.DataLayer.Repositories;
using TaxManagement.Infrastructure.DBContext;
using TaxManagement.Entities.Models;
using TaxManagement.Entities.Enums;

namespace TaxManagement
{
    public class Program
    {
        public static void Main(String[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Services 
            builder.Services.AddControllers();

            builder.Services.AddAutoMapper(typeof(ModelMappers));

            builder.Services.AddDbContext<TaxDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<ITaxRepository, TaxRepository>();
            builder.Services.AddScoped<ITaxService, TaxService>();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<TaxDbContext>();
                dbContext.Database.Migrate();

                if (!dbContext.Taxes.Any())
                {
                    dbContext.Taxes.AddRange(
                        new Tax
                        {
                            
                            FormType = FormType.ITR1,       
                            FilingDate = DateTime.Now.AddDays(-10),
                            TotalTaxAmount = 1000.50m,
                            UserId = 1
                        },
                        new Tax
                        {
                            FormType = FormType.ITR3,
                            FilingDate = DateTime.Now.AddDays(-5),
                            TotalTaxAmount = 2500.75m,
                            UserId = 2
                        },
                        new Tax
                        {
                            FormType = FormType.ITR2,               
                            FilingDate = DateTime.Now.AddDays(-20),
                            TotalTaxAmount = 1750.00m,
                            UserId = 3
                        },
                        new Tax
                        {
                            FormType = FormType.ITR4,
                            FilingDate = DateTime.Now.AddDays(-15),
                            TotalTaxAmount = 3200.40m,
                            UserId = 4
                        }

                    );
                    dbContext.SaveChanges();
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }



            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();


        }
    }
}

// # Navigate to the root folder or solution folder, then run:
//dotnet ef migrations add InitialCreate --project TaxManagement.Infrastructure --startup-project TaxManagement --output-dir Migrations


//dotnet ef database update --project TaxManagement.Infrastructure --startup-project TaxManagement
