// <copyright file="LedgerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Application.Ledger.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Registers the services of the general ledger that are not MediatR handlers or validators (those are found by the assembly
/// scan of the "FatturaFacile.Application.Ledger" namespace). Later general ledger slices add their services here.
/// </summary>
public static class LedgerRegistration
{
    /// <summary>
    /// Registers the general ledger helpers: the account presenter, the UI copy reader, the default mapping writer, the accounting template engine, the posting
    /// account resolver, the ledger settings composer, the accounting access check and the fiscal calendar closing services (close checklist,
    /// period and year closing, year-end workflow).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddLedger(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LedgerAccountPresenter>();
        _ = services.AddScoped<LedgerUiCopy>();
        _ = services.AddScoped<DefaultMappingWriter>();
        _ = services.AddScoped<AccountingTemplateEngine>();
        _ = services.AddScoped<PostingAccountResolver>();
        _ = services.AddScoped<LedgerSettingsComposer>();
        _ = services.AddScoped<LedgerAccountingAccess>();
        _ = services.AddScoped<ClosingActor>();
        _ = services.AddScoped<FiscalCalendarRepositories>();
        _ = services.AddScoped<FiscalYearOpener>();
        _ = services.AddScoped<PeriodCloseChecklistService>();
        _ = services.AddScoped<PeriodClosingService>();
        _ = services.AddScoped<YearEndClosingWorkflow>();
        _ = services.AddScoped<PeriodLockChecker>();
        _ = services.AddScoped<FiscalPeriodResolver>();
        _ = services.AddScoped<AccountingCurrency>();
        _ = services.AddScoped<LedgerPostingAccounts>();
        _ = services.AddScoped<JournalNumberAssigner>();
        _ = services.AddScoped<SubledgerOpenItems>();
        _ = services.AddScoped<JournalSubledgerWriter>();
        _ = services.AddScoped<JournalPostingService>();
        _ = services.AddScoped<LedgerBalanceReader>();
        _ = services.AddScoped<ManualJournalService>();
        _ = services.AddScoped<RecurringJournalService>();
        _ = services.AddScoped<ScheduledReversalService>();
        _ = services.AddScoped<AccrualJournalPoster>();
        _ = services.AddScoped<AccrualSourceReader>();
        _ = services.AddScoped<AccrualScheduleService>();
        _ = services.AddScoped<AccrualService>();
        _ = services.AddScoped<AccrualClosingService>();
        _ = services.AddScoped<AccrualReconciliationExporter>();
        _ = services.AddScoped<FxOpenItemReader>();
        _ = services.AddScoped<UnrealisedGainPolicy>();
        _ = services.AddScoped<OpenItemFxRevaluationService>();
        _ = services.AddScoped<JournalLetteringService>();
        _ = services.AddScoped<ControlAccountReader>();
        _ = services.AddScoped<AccountingReconciliationService>();
        _ = services.AddScoped<PayrollLedgerService>();
        _ = services.AddScoped<IYearEndJournalGateway, JournalYearEndGateway>();
        _ = services.AddScoped<IPeriodCloseLedgerReader, JournalPeriodCloseReader>();
        _ = services.AddScoped<IAccountingTemplateJournalPoster, AccountingTemplateJournalPoster>();
        return services;
    }
}
