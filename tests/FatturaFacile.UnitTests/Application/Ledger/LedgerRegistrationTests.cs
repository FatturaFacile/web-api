// <copyright file="LedgerRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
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
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Application.Ledger.Withholding;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerRegistrationTests
{
    [Fact]
    public void AddLedger_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        var result = services.AddLedger();

        Assert.Same(services, result);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerAccountPresenter) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerUiCopy) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(DefaultMappingWriter) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(AccountingTemplateEngine) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PostingAccountResolver) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerSettingsComposer) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerAccountingAccess) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(ClosingActor) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(FiscalCalendarRepositories) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(FiscalYearOpener) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PeriodCloseChecklistService) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PeriodClosingService) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(YearEndClosingWorkflow) && d.Lifetime == ServiceLifetime.Scoped);
    }

    [Theory]
    [InlineData(typeof(ScheduledReversalService))]
    [InlineData(typeof(AccrualJournalPoster))]
    [InlineData(typeof(AccrualSourceReader))]
    [InlineData(typeof(AccrualScheduleService))]
    [InlineData(typeof(AccrualService))]
    [InlineData(typeof(AccrualClosingService))]
    [InlineData(typeof(AccrualReconciliationExporter))]
    [InlineData(typeof(FxOpenItemReader))]
    [InlineData(typeof(UnrealisedGainPolicy))]
    [InlineData(typeof(OpenItemFxRevaluationService))]
    [InlineData(typeof(JournalLetteringService))]
    [InlineData(typeof(ControlAccountReader))]
    [InlineData(typeof(AccountingReconciliationService))]
    [InlineData(typeof(PayrollLedgerService))]
    [InlineData(typeof(LedgerBudgetStore))]
    [InlineData(typeof(BudgetActualsReader))]
    [InlineData(typeof(BudgetVarianceService))]
    [InlineData(typeof(BudgetForecastService))]
    [InlineData(typeof(LedgerReportReader))]
    [InlineData(typeof(PresentationScaleResolver))]
    [InlineData(typeof(TrialBalanceReportService))]
    [InlineData(typeof(IncomeStatementReportService))]
    [InlineData(typeof(BalanceSheetReportService))]
    [InlineData(typeof(AccountLedgerReportService))]
    [InlineData(typeof(DimensionReportService))]
    [InlineData(typeof(AuditTrailReader))]
    [InlineData(typeof(ConsolidationPeriodCheck))]
    [InlineData(typeof(MemberTenantScope))]
    [InlineData(typeof(ConsolidationRates))]
    [InlineData(typeof(ConsolidationInputsLoader))]
    [InlineData(typeof(ConsolidationRunStore))]
    [InlineData(typeof(ConsolidationRunEraser))]
    [InlineData(typeof(ConsolidatedStatementService))]
    [InlineData(typeof(VatLedgerReader))]
    [InlineData(typeof(VatSettlementCalculationService))]
    [InlineData(typeof(VatSettlementPostingService))]
    [InlineData(typeof(VatAnnualReconciliationService))]
    [InlineData(typeof(VatRegisterBook))]
    [InlineData(typeof(UsSalesTaxRateResolver))]
    [InlineData(typeof(UsSalesTaxCalculationService))]
    [InlineData(typeof(UsSalesTaxPreloadService))]
    [InlineData(typeof(Us1099SummaryService))]
    [InlineData(typeof(VatPeriodSettlementService))]
    [InlineData(typeof(WithholdingSettlementCalculationService))]
    [InlineData(typeof(WithholdingSettlementPaymentService))]
    [InlineData(typeof(EnasarcoCommissionReader))]
    [InlineData(typeof(EnasarcoPrincipalStatementService))]
    [InlineData(typeof(CountryVatReturnService))]
    [InlineData(typeof(GeneralLedgerReader))]
    public void AddLedger_RegistersTheAccrualReconciliationPayrollBudgetReportAndAuditTrailServices(Type service)
    {
        var services = new ServiceCollection();

        _ = services.AddLedger();

        Assert.Contains(services, d => d.ServiceType == service && d.Lifetime == ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddLedger_ReadsTheMembersThroughTheTenantScopedReader()
    {
        var services = new ServiceCollection();

        _ = services.AddLedger();

        Assert.Contains(services, d => d.ServiceType == typeof(IMemberLedgerReader) && d.ImplementationType == typeof(TenantScopedMemberLedgerReader) && d.Lifetime == ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddLedger_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerRegistration.AddLedger(null!));
}
