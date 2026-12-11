// <copyright file="ReturnsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Application.Returns.Warranties;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Returns;

/// <summary>
/// Registers the services of the returns module (customer returns, RMAs, warranties, supplier returns).
/// </summary>
public static class ReturnsRegistration
{
    /// <summary>Adds the returns services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddReturns(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ReturnsSettingsProvider>();
        _ = services.AddScoped<ReturnsSettingsReader>();
        _ = services.AddScoped<WarrantyAssembler>();
        _ = services.AddScoped<ReturnsNumbering>();
        _ = services.AddScoped<ReturnsApprovalAccess>();
        _ = services.AddScoped<IReasonCodeUsage, CustomerReturnReasonUsage>();
        _ = services.AddScoped<CustomerReturnAssembler>();
        _ = services.AddScoped<CustomerReturnReader>();
        _ = services.AddScoped<ReturnEligibilityEvaluator>();
        _ = services.AddScoped<CreditNoteChecker>();
        return services;
    }
}
