// <copyright file="LeaseAccountingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Contracts;
using FatturaFacile.Application.LeaseAccounting.Posting;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.LeaseAccounting;

/// <summary>Registers the services of the lease accounting module.</summary>
public static class LeaseAccountingRegistration
{
    /// <summary>Adds the lease accounting services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddLeaseAccounting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LeaseAccess>();
        _ = services.AddScoped<LeaseLookups>();
        _ = services.AddScoped<LeaseLedgerPoster>();
        _ = services.AddScoped<LeasePeriodPoster>();
        return services;
    }
}
