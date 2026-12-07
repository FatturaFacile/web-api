// <copyright file="BankingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Banking.Statements;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Banking;

/// <summary>
/// Registers the services of the banking module: the statement import and reconciliation (the handlers and the validators of the
/// "Banking.Statements", "Banking.Iso20022" and "Banking.Rules" namespaces are found by the MediatR and FluentValidation scans).
/// </summary>
public static class BankingRegistration
{
    /// <summary>
    /// Registers the banking services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddBanking(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IBankLedgerAccountResolver, BankLedgerAccountResolver>();
        _ = services.AddScoped<BankingRepositories>();
        _ = services.AddScoped<BankLineMatcher>();
        _ = services.AddScoped<BankLinePaymentBooker>();
        _ = services.AddScoped<BankLineCategoryPoster>();
        _ = services.AddScoped<BankLineReconciler>();
        _ = services.AddScoped<BankStatementImporter>();
        _ = services.AddScoped<BankStatementAssembler>();
        _ = services.AddScoped<ReconciliationLinePager>();
        _ = services.AddScoped<Pain001PaymentPlanner>();
        return services;
    }
}
