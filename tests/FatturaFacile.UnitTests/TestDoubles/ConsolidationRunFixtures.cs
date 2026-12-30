// <copyright file="ConsolidationRunFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The consolidation harness with what a run is loaded from: the fiscal year and period of January 2026 of the group owner, exchange
/// rates, a mocked member ledger reader and the real inputs loader and rates.
/// </summary>
public sealed class ConsolidationRunFixtures
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsolidationRunFixtures"/> class.
    /// </summary>
    public ConsolidationRunFixtures()
    {
        Year = new FiscalYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        Period = new FiscalPeriod(Year.Id, 1, "January", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        Years.Items.Add(Year);
        Periods.Items.Add(Period);
        Ledgers
            .Setup(l => l.ReadAsync(It.IsAny<Guid>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemberLedger("EUR", []));
        Freezer = new InvoiceExchangeRateFreezer(Harness.Tenants, Harness.TenantProvider.Object, ExchangeRates);
        Rates = new ConsolidationRates(Freezer);
        Calendar = new StatementCalendar(Periods, Years);
        Loader = new ConsolidationInputsLoader(
            Harness.Store,
            Harness.Directory,
            Ledgers.Object,
            Rates,
            Calendar,
            Harness.AccountMappings,
            Harness.Relations,
            Harness.RelationMappings,
            Harness.Acquisitions,
            Harness.Adjustments,
            Harness.Impairments,
            Harness.Dividends,
            Harness.Transactions,
            PeriodRates);
    }

    /// <summary>
    /// Gets the consolidation harness.
    /// </summary>
    public ConsolidationHarness Harness { get; } = new();

    /// <summary>
    /// Gets the fiscal year of the group owner.
    /// </summary>
    public FiscalYear Year { get; }

    /// <summary>
    /// Gets the fiscal period of January 2026.
    /// </summary>
    public FiscalPeriod Period { get; }

    /// <summary>
    /// Gets the fiscal years.
    /// </summary>
    public InMemoryRepository<FiscalYear> Years { get; } = new();

    /// <summary>
    /// Gets the fiscal periods.
    /// </summary>
    public InMemoryRepository<FiscalPeriod> Periods { get; } = new();

    /// <summary>
    /// Gets the exchange rates of the group owner.
    /// </summary>
    public InMemoryRepository<ExchangeRate> ExchangeRates { get; } = new();

    /// <summary>
    /// Gets the rates the group fixed for period ends.
    /// </summary>
    public InMemoryRepository<IntercompanyPeriodRate> PeriodRates { get; } = new();

    /// <summary>
    /// Gets the member ledger reader double.
    /// </summary>
    public Mock<IMemberLedgerReader> Ledgers { get; } = new();

    /// <summary>
    /// Gets the exchange rate resolver.
    /// </summary>
    public InvoiceExchangeRateFreezer Freezer { get; }

    /// <summary>
    /// Gets the consolidation rates.
    /// </summary>
    public ConsolidationRates Rates { get; }

    /// <summary>
    /// Gets the fiscal calendar lookups.
    /// </summary>
    public StatementCalendar Calendar { get; }

    /// <summary>
    /// Gets the inputs loader.
    /// </summary>
    public ConsolidationInputsLoader Loader { get; }

    /// <summary>
    /// Builds the balance of an account of a member.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <param name="net">The balance (debit less credit).</param>
    /// <returns>The balance.</returns>
    public static MemberAccountBalance Balance(string code, string type, decimal net) =>
        new(Guid.NewGuid(), code, "Account " + code, type, net);

    /// <summary>
    /// Sets the figures the ledger reader returns for a member.
    /// </summary>
    /// <param name="tenant">The member.</param>
    /// <param name="currency">The currency of the member.</param>
    /// <param name="accounts">The balances.</param>
    public void SetLedger(Tenant tenant, string currency, params MemberAccountBalance[] accounts)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        Ledgers
            .Setup(l => l.ReadAsync(tenant.Id, It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemberLedger(currency, accounts));
    }

    /// <summary>
    /// Adds an exchange rate of the group owner.
    /// </summary>
    /// <param name="source">The source currency.</param>
    /// <param name="target">The target currency.</param>
    /// <param name="date">The day of the rate.</param>
    /// <param name="rate">The rate.</param>
    public void AddRate(string source, string target, DateOnly date, decimal rate) =>
        ExchangeRates.Items.Add(new ExchangeRate(source, target, date, rate));
}
