// <copyright file="StatementHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real financial statement services on in-memory repositories, built on the <see cref="ReportHarness"/> (2026 fiscal year with its
/// twelve periods). <see cref="Classify"/> gives the accounts their reporting class and <see cref="SeedYear"/> posts the January
/// activity of a small company.
/// </summary>
public sealed class StatementHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StatementHarness"/> class.
    /// </summary>
    public StatementHarness()
    {
        Receivable = Ledger.AddAccount("1200");
        Inventory = Ledger.AddAccount("1300");
        Fixed = Ledger.AddAccount("1700");
        Depreciation = Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        Calendar = new StatementCalendar(Ledger.FiscalPeriods, Ledger.FiscalYears);
        Classes = new AccountReportingClasses(Ledger.Accounts);
        CashFlow = new CashFlowService(Reports.Reader, Classes, Reports.Scales);
        Ratios = new FinancialRatiosService(Reports.Reader, Classes, Reports.Journals.Currency);
    }

    /// <summary>
    /// Gets the report harness.
    /// </summary>
    public ReportHarness Reports { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Reports.Ledger;

    /// <summary>
    /// Gets the 2026 fiscal year.
    /// </summary>
    public FiscalYear Year => Reports.Journals.Year;

    /// <summary>
    /// Gets the receivable account 1200.
    /// </summary>
    public LedgerAccount Receivable { get; }

    /// <summary>
    /// Gets the inventory account 1300.
    /// </summary>
    public LedgerAccount Inventory { get; }

    /// <summary>
    /// Gets the fixed asset account 1700.
    /// </summary>
    public LedgerAccount Fixed { get; }

    /// <summary>
    /// Gets the depreciation expense account 6100.
    /// </summary>
    public LedgerAccount Depreciation { get; }

    /// <summary>
    /// Gets the Swiss notes.
    /// </summary>
    public InMemoryRepository<SwissStatutoryNote> Notes { get; } = new();

    /// <summary>
    /// Gets the fiscal calendar lookups.
    /// </summary>
    public StatementCalendar Calendar { get; }

    /// <summary>
    /// Gets the reporting classes reader.
    /// </summary>
    public AccountReportingClasses Classes { get; }

    /// <summary>
    /// Gets the cash flow service.
    /// </summary>
    public CashFlowService CashFlow { get; }

    /// <summary>
    /// Gets the ratios service.
    /// </summary>
    public FinancialRatiosService Ratios { get; }

    /// <summary>
    /// Finds a period of the 2026 fiscal year.
    /// </summary>
    /// <param name="number">The period number, 1 to 12.</param>
    /// <returns>The period.</returns>
    public FiscalPeriod Period(int number) =>
        Ledger.FiscalPeriods.Items.Single(p => p.FiscalYearId == Year.Id && p.PeriodNumber == number);

    /// <summary>
    /// Gives the accounts their reporting class: cash, receivable, inventory, fixed assets, payable (current liability), capital
    /// (equity) and depreciation (non-cash expense).
    /// </summary>
    public void Classify()
    {
        Reports.Cash.SetReportingClass(ReportingClasses.Cash);
        Receivable.SetReportingClass(ReportingClasses.Receivable);
        Inventory.SetReportingClass(ReportingClasses.Inventory);
        Fixed.SetReportingClass(ReportingClasses.NonCurrentAsset);
        Reports.Payable.SetReportingClass(ReportingClasses.CurrentLiability);
        Reports.Capital.SetReportingClass(ReportingClasses.Equity);
        Depreciation.SetReportingClass(ReportingClasses.NonCashExpense);
    }

    /// <summary>
    /// Posts the January 2026 activity: capital 1000 in cash, a sale of 500 on credit of which 300 is collected, an expense of 100
    /// paid, depreciation of 50 against the fixed assets, equipment of 200 bought for cash and inventory of 80 on credit. Net income
    /// is 350 and the cash goes up by 1000.
    /// </summary>
    public void SeedYear()
    {
        _ = Reports.AddPair(January(2), Reports.Cash, Reports.Capital, 1000m);
        _ = Reports.AddPair(January(10), Receivable, Reports.Sales, 500m);
        _ = Reports.AddPair(January(15), Reports.Cash, Receivable, 300m);
        _ = Reports.AddPair(January(16), Reports.Expense, Reports.Cash, 100m);
        _ = Reports.AddPair(January(20), Depreciation, Fixed, 50m);
        _ = Reports.AddPair(January(21), Fixed, Reports.Cash, 200m);
        _ = Reports.AddPair(January(22), Inventory, Reports.Payable, 80m);
    }

    private static DateOnly January(int day) => new(2026, 1, day);
}
