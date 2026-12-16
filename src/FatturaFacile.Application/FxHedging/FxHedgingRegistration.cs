// <copyright file="FxHedgingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Application.FxHedging.Securities;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.FxHedging;

/// <summary>Registers the services of the FX hedging and treasury module.</summary>
public static class FxHedgingRegistration
{
    /// <summary>Adds the FX hedging services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddFxHedging(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<FxTenantProfile>();
        _ = services.AddScoped<FxRateBook>();
        _ = services.AddScoped<FxMarketRateStore>();
        _ = services.AddScoped<AccountMappingReader>();
        _ = services.AddScoped<ContractWriter>();
        _ = services.AddScoped<FxAccountingStrategies>();
        _ = services.AddScoped<FxLedgerPoster>();
        _ = services.AddScoped<FxCommercialItems>();
        _ = services.AddScoped<FxExposureSources>();
        _ = services.AddScoped<FxExposureCalculator>();
        _ = services.AddScoped<HoldingWriter>();
        _ = services.AddScoped<SecurityTransactionRecorder>();
        _ = services.AddScoped<SecuritiesOverviewBuilder>();
        _ = services.AddScoped<CashPoolReader>();
        _ = services.AddScoped<CashPoolWriter>();
        _ = services.AddScoped<CashPoolStatusWriter>();
        _ = services.AddScoped<FxSafeHarbourChecker>();
        _ = services.AddScoped<FxPoolCompliance>();
        _ = services.AddScoped<FxScalarStatementBuilder>();
        return services;
    }
}
