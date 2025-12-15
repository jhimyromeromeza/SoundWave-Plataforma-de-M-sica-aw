using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Assignments.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Repositories;
using SoundWave.Platform.u202321510.Shared.Domain.Repositories;
using SoundWave.Platform.u202321510.Tracking.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using UnitOfWork = SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Repositories.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseParameterTransformer()));
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options => options.EnableAnnotations());

//add connection database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (connectionString is null)
        throw new Exception("Database connection string not found");

    options.UseMySQL(connectionString, mySqlOptions =>
        {
            mySqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
        })
        .UseSnakeCaseNamingConvention()
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableDetailedErrors();
});

// dependency injection
// Bounded Context Services Registration
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.AddTrackingContextServices();
builder.AddAssignmentsContextServices();

// // Mediator Configuration
builder.Services.AddCortexMediator(builder.Configuration, [typeof(Program)]);

var app = builder.Build();

// Verify Database Creation
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    await AssignmentsDatabaseInitializer.InitializeAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();