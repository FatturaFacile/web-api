// <copyright file="BeekeepingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Dependency injection registration for the beekeeping module services.
/// </summary>
public static class BeekeepingRegistration
{
    /// <summary>Adds the beekeeping services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddBeekeeping(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<WithdrawalGuard>();
        _ = services.AddScoped<HiveDtoFactory>();
        _ = services.AddScoped<InspectionRecorder>();
        _ = services.AddScoped<TaxProfiles>();
        _ = services.AddScoped<ExtractionBatchReader>();
        _ = services.AddScoped<TraceabilityReader>();
        _ = services.AddScoped<PackagingStockIssuer>();
        _ = services.AddScoped<BeekeepingDocumentKit>();
        return services;
    }
}
