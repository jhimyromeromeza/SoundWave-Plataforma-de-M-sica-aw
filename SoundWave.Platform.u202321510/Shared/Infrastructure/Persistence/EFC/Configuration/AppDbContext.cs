using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Configuration.Extensions;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using SoundWave.Platform.u202321510.Tracking.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Represents the application's database context using Entity Framework Core.
/// </summary>
/// <param name="options">The options for configuring the context.</param>
public class AppDbContext(DbContextOptions options): DbContext(options)
{
    /// <summary>
    ///     Configures the database context options.
    /// </summary>
    /// <param name="builder">The options' builder.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Add the created and updated interceptor
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     Configures the model for the database context.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        //Tracking context
        
        // Assignments Context
        builder.ApplyAssignmentsConfiguration();
        
        // Tracking Context
        builder.ApplyTrackingConfiguration();
        
        
        // Use snake case for database objects and pluralization for table names
        builder.UseSnakeCaseNamingConvention();
    }
}