// <copyright file="TreasuryRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.BankAccounts;
using FatturaFacile.Application.Treasury.CashForecasts;
using FatturaFacile.Application.Treasury.CashRegisters;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Application.Treasury.FxRisk;
using FatturaFacile.Application.Treasury.Liquidity;
using FatturaFacile.Application.Treasury.Movements;
using FatturaFacile.Application.Treasury.OpenBanking;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Application.Treasury.PaymentFlows;
using FatturaFacile.Application.Treasury.PaymentProposals;
using FatturaFacile.Application.Treasury.Reconciliations;
using FatturaFacile.Application.Treasury.Riba;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Treasury;

/// <summary>
/// Registers the services of the treasury module.
/// </summary>
public static class TreasuryRegistration
{
    /// <summary>Adds the treasury services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddTreasury(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<BankAccountLookups>();
        _ = services.AddScoped<BankBalanceReader>();
        _ = services.AddScoped<TreasuryLedgerAccounts>();
        _ = services.AddScoped<TreasuryMovementPoster>();
        _ = services.AddScoped<CashRegisterBooker>();
        _ = services.AddScoped<PaymentProposalPlanner>();
        _ = services.AddScoped<LiquidityFlowReader>();
        _ = services.AddScoped<CashForecastLineBuilder>();
        _ = services.AddScoped<PaymentBatchXmlRenderer>();
        _ = services.AddScoped<PaymentBatchFactory>();
        _ = services.AddScoped<PaymentBatchApprover>();
        _ = services.AddScoped<PaymentProposalDiscounts>();
        _ = services.AddScoped<PaymentLineSettler>();
        _ = services.AddScoped<PaymentBatchOutcomeApplier>();
        _ = services.AddScoped<PaymentBatchPain002Applier>();
        _ = services.AddScoped<RibaRepositories>();
        _ = services.AddScoped<RibaReceiptPreparer>();
        _ = services.AddScoped<RibaSettler>();
        _ = services.AddScoped<ReconciliationRepositories>();
        _ = services.AddScoped<PaymentLineMatcher>();
        _ = services.AddScoped<IntercompanyTransferService>();
        _ = services.AddScoped<OpenBankingAccess>();
        _ = services.AddScoped<PaymentFlowPreparer>();
        _ = services.AddScoped<BankFxRevaluationService>();
        _ = services.AddScoped<F24.F24DelegationStore>();
        _ = services.AddScoped<F24.F24IssueTranslator>();
        _ = services.AddScoped<F24.F24ComplianceChecker>();
        _ = services.AddScoped<F24.F24PrefillService>();
        _ = services.AddScoped<F24.F24SettlementPoster>();
        _ = services.AddScoped<SddMandates.SddMandateStore>();
        _ = services.AddScoped<SddCollections.SddCandidateReader>();
        _ = services.AddScoped<SddCollections.SddNoticeSender>();
        _ = services.AddScoped<SddCollections.SddBatchStore>();
        _ = services.AddScoped<Seda.SedaSettler>();
        _ = services.AddScoped<SmartReconciliation.SmartRepositories>();
        _ = services.AddScoped<SmartReconciliation.SmartSettingsReader>();
        _ = services.AddScoped<SmartReconciliation.SmartReconciliationEngine>();
        _ = services.AddScoped<SmartReconciliation.SmartProposalStore>();
        _ = services.AddScoped<SmartReconciliation.SmartBookingServices>();
        _ = services.AddScoped<SmartReconciliation.SmartProposalApplier>();
        _ = services.AddScoped<Currencies.Rates.RateSelector>();
        _ = services.AddScoped<Currencies.Sync.RateSyncRunner>();
        _ = services.AddScoped<Currencies.Settings.CurrencySettingsReader>();
        _ = services.AddScoped<Currencies.Settings.CurrencyUsageChecker>();
        _ = services.AddScoped<Currencies.Positions.CurrencyPositionReader>();
        _ = services.AddScoped<Currencies.Positions.CurrencyRateLookup>();
        _ = services.AddScoped<Currencies.Revaluations.CurrencyFxRevaluationStore>();
        _ = services.AddScoped<Currencies.Revaluations.FxRevaluationPoster>();
        _ = services.AddScoped<SddReturns.SddReturnRecorder>();
        return services;
    }
}
