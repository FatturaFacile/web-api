// <copyright file="BillsPortfolioRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Effects;
using FatturaFacile.Application.BillsPortfolio.Forms;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Application.BillsPortfolio.Protests;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.BillsPortfolio;

/// <summary>
/// Registers the services of the bills and checks portfolio.
/// </summary>
public static class BillsPortfolioRegistration
{
    /// <summary>Adds the portfolio services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddBillsPortfolio(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<StampRuleResolver>();
        _ = services.AddScoped<InstallmentPortfolio>();
        _ = services.AddScoped<PortfolioPayables>();
        _ = services.AddScoped<EffectCoverage>();
        _ = services.AddScoped<EffectRegistrationPoster>();
        _ = services.AddScoped<EffectReader>();
        _ = services.AddScoped<AccountDefaultReader>();
        _ = services.AddScoped<EffectNumbering>();
        _ = services.AddScoped<PortfolioLedger>();
        _ = services.AddScoped<EffectTrail>();
        _ = services.AddScoped<ReopenedReceivables>();
        _ = services.AddScoped<PortfolioCases>();
        _ = services.AddScoped<RenewalCalculator>();
        _ = services.AddScoped<RenewalSchedule>();
        _ = services.AddScoped<DossierReader>();
        _ = services.AddScoped<ReturnPreparer>();
        _ = services.AddScoped<ReturnSchedule>();
        _ = services.AddScoped<CustomerCreditBlocker>();
        _ = services.AddScoped<BillFormRenderer>();
        _ = services.AddScoped<CastellettoReader>();
        _ = services.AddScoped<ListItems>();
        _ = services.AddScoped<DiscountListPlanner>();
        _ = services.AddScoped<DiscountListWriter>();
        _ = services.AddScoped<DiscountListPresentation>();
        _ = services.AddScoped<DiscountListReader>();
        return services;
    }
}
