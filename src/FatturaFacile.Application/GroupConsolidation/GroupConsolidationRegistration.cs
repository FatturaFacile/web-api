// <copyright file="GroupConsolidationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Registers the services of the group consolidation module.</summary>
public static class GroupConsolidationRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddGroupConsolidation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PerimeterViews>();
        _ = services.AddScoped<OwnershipNodeViews>();
        _ = services.AddScoped<PerimeterAuditor>();
        _ = services.AddScoped<GroupCompanyDirectory>();
        _ = services.AddScoped<GroupPackageStore>();
        _ = services.AddScoped<GroupPackageExtractor>();
        _ = services.AddScoped<GroupValidationService>();
        _ = services.AddScoped<GroupRunStore>();
        _ = services.AddScoped<GroupJournalViews>();
        _ = services.AddScoped<GroupDataEraser>();
        _ = services.AddScoped<GroupLotViews>();
        _ = services.AddScoped<GroupWorksheetService>();
        _ = services.AddScoped<GroupMatrixBuilder>();
        return services;
    }
}
