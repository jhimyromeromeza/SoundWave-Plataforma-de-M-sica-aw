using Humanizer;
using Microsoft.EntityFrameworkCore;

namespace SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Provides extension methods for ModelBuilder to apply naming conventions.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies snake_case naming convention to the model.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void UseSnakeCaseNamingConvention(this ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
                continue;
            // Columns to snake_case
            foreach (var property in entityType.GetProperties())
            {
                property.SetColumnName(property.Name.Underscore().ToLowerInvariant());
            }

            // Tables to snake_case plural
            var desiredTableName = entityType.ClrType.Name
                .Pluralize()
                .Underscore()
                .ToLowerInvariant();

            entityType.SetTableName(desiredTableName);
        }
    }
}