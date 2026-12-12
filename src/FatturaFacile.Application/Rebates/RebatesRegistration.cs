// <copyright file="RebatesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Agreements;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Promotions;
using FatturaFacile.Application.Rebates.Proposals;
using FatturaFacile.Application.Rebates.Runs;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Rebates;

/// <summary>
/// Registers the services of the rebates module.
/// </summary>
public static class RebatesRegistration
{
    /// <summary>Adds the rebates services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddRebates(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RebateAgreementReader>();
        _ = services.AddScoped<RebateAgreementLookups>();
        _ = services.AddScoped<RebateTierSync>();
        _ = services.AddScoped<RebateVolumeReader>();
        _ = services.AddScoped<RebateEarnings>();
        _ = services.AddScoped<RebateAccrualService>();
        _ = services.AddScoped<IRebateLedgerPoster, LedgerRebateLedgerPoster>();
        _ = services.AddScoped<RebateSetOffTarget>();
        _ = services.AddScoped<RebateProposalLineBuilder>();
        _ = services.AddScoped<RebateProposalReader>();
        _ = services.AddScoped<RebatePromotionLookups>();
        return services;
    }
}
