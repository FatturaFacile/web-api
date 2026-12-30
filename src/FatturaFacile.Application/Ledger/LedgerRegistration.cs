// <copyright file="LedgerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Application.Ledger.Withholding;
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
        _ = services.AddScoped<IPeriodPermissions, RoleAccessPeriodPermissions>();
        _ = services.AddScoped<IPostingDateGuard, PostingDateGuard>();
        _ = services.AddScoped<PeriodAuditTrail>();
        _ = services.AddScoped<IYearEndPreconditions, YearEndPreconditions>();
        _ = services.AddScoped<NextYearActivityReader>();
        _ = services.AddScoped<FiscalPeriodResolver>();
        _ = services.AddScoped<AccountingCurrency>();
        _ = services.AddScoped<LedgerPostingAccounts>();
        _ = services.AddScoped<JournalNumberAssigner>();
        _ = services.AddScoped<SubledgerOpenItems>();
        _ = services.AddScoped<JournalSubledgerWriter>();
        _ = services.AddScoped<JournalPostingService>();
        _ = services.AddScoped<LedgerSourcePoster>();
        _ = services.AddScoped<LedgerDefaultAccounts>();
        _ = services.AddScoped<RealisedExchange>();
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
        _ = services.AddScoped<LedgerBudgetStore>();
        _ = services.AddScoped<BudgetActualsReader>();
        _ = services.AddScoped<BudgetVarianceService>();
        _ = services.AddScoped<BudgetForecastService>();
        _ = services.AddScoped<ConsolidationTenantDirectory>();
        _ = services.AddScoped<ConsolidationGroupStore>();
        _ = services.AddScoped<ConsolidationMemberCheck>();
        _ = services.AddScoped<ConsolidationAcquisitionStore>();
        _ = services.AddScoped<ConsolidationRelationEraser>();
        _ = services.AddScoped<ConsolidationAcquisitionEraser>();
        _ = services.AddScoped<ConsolidationPeriodCheck>();
        _ = services.AddScoped<MemberTenantScope>();
        _ = services.AddScoped<IMemberLedgerReader, TenantScopedMemberLedgerReader>();
        _ = services.AddScoped<ConsolidationRates>();
        _ = services.AddScoped<ConsolidationInputsLoader>();
        _ = services.AddScoped<ConsolidationRunStore>();
        _ = services.AddScoped<ConsolidationRunEraser>();
        _ = services.AddScoped<ConsolidatedStatementService>();
        _ = services.AddScoped<LedgerReportReader>();
        _ = services.AddScoped<PresentationScaleResolver>();
        _ = services.AddScoped<TrialBalanceReportService>();
        _ = services.AddScoped<IncomeStatementReportService>();
        _ = services.AddScoped<BalanceSheetReportService>();
        _ = services.AddScoped<AccountLedgerReportService>();
        _ = services.AddScoped<DimensionReportService>();
        _ = services.AddScoped<AuditTrailReader>();
        _ = services.AddScoped<StatementCalendar>();
        _ = services.AddScoped<AccountReportingClasses>();
        _ = services.AddScoped<CashFlowService>();
        _ = services.AddScoped<FinancialRatiosService>();
        _ = services.AddScoped<VatAccountResolver>();
        _ = services.AddScoped<VatLedgerReader>();
        _ = services.AddScoped<VatSettlementCalculationService>();
        _ = services.AddScoped<VatSettlementPostingService>();
        _ = services.AddScoped<VatAnnualReconciliationService>();
        _ = services.AddScoped<VatRegisterBook>();
        _ = services.AddScoped<VatPeriodSettlementService>();
        _ = services.AddScoped<WithholdingSettlementCalculationService>();
        _ = services.AddScoped<WithholdingSettlementPaymentService>();
        _ = services.AddScoped<EnasarcoCommissionReader>();
        _ = services.AddScoped<EnasarcoPrincipalStatementService>();
        _ = services.AddScoped<UsSalesTaxRateResolver>();
        _ = services.AddScoped<UsSalesTaxCalculationService>();
        _ = services.AddScoped<UsSalesTaxPreloadService>();
        _ = services.AddScoped<Us1099SummaryService>();
        _ = services.AddScoped<CountryVatReturnService>();
        _ = services.AddScoped<GeneralLedgerReader>();
        _ = services.AddScoped<IYearEndJournalGateway, JournalYearEndGateway>();
        _ = services.AddScoped<IPeriodCloseLedgerReader, JournalPeriodCloseReader>();
        _ = services.AddScoped<IAccountingTemplateJournalPoster, AccountingTemplateJournalPoster>();
        return services;
    }
}
