// <copyright file="GrIrClosingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Registers the services of the GR/IR closings.
/// </summary>
public static class GrIrClosingRegistration
{
    /// <summary>
    /// Adds the GR/IR closing services; the invoiced-quantity reader defaults to "nothing invoiced" until the invoice
    /// matching registers its own.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddGrIrClosings(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IGrIrInvoicedQuantityReader, NoGrIrInvoicedQuantities>();
        _ = services.AddScoped<GrIrMovementReader>();
        _ = services.AddScoped<GrIrOpenItemReader>();
        _ = services.AddScoped<GrIrAccountMappingResolver>();
        _ = services.AddScoped<GrIrClosingLoader>();
        _ = services.AddScoped<IGrIrJournalPoster, GrIrJournalPoster>();
        _ = services.AddScoped<GrIrClosingReverser>();
        _ = services.AddScoped<GrIrPeriodCloser>();
        return services;
    }
}
