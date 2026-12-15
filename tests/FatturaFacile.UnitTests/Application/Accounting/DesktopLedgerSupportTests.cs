// <copyright file="DesktopLedgerSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The small pieces of the desktop ledger: the fiscal calendar, the ledger book conversion, the chart reader and the registration.
/// </summary>
public sealed class DesktopLedgerSupportTests : IDisposable
{
    private readonly DesktopStore _store = new();

    [Fact]
    public async Task FiscalCalendar_KeepsAnOpenPeriod()
    {
        var years = _store.Posting.Ledger.FiscalYears.Items.Count;

        await _store.Calendar.EnsureOpenAsync(new DateOnly(2026, 3, 9), CancellationToken.None);

        Assert.Equal(years, _store.Posting.Ledger.FiscalYears.Items.Count);
    }

    [Fact]
    public async Task FiscalCalendar_OpensTheCalendarYearOfADateWithoutAPeriod_Once()
    {
        await _store.Calendar.EnsureOpenAsync(new DateOnly(2029, 9, 9), CancellationToken.None);
        await _store.Calendar.EnsureOpenAsync(new DateOnly(2029, 1, 1), CancellationToken.None);

        var year = Assert.Single(_store.Posting.Ledger.FiscalYears.Items, y => string.Equals(y.YearCode, "FY2029", StringComparison.Ordinal));
        Assert.Equal((new DateOnly(2029, 1, 1), new DateOnly(2029, 12, 31)), (year.StartDate, year.EndDate));
        Assert.Equal(12, _store.Posting.Ledger.FiscalPeriods.Items.Count(p => p.FiscalYearId == year.Id));
    }

    [Theory]
    [InlineData(LedgerBook.Statutory, "statutory")]
    [InlineData(LedgerBook.Tax, "tax")]
    [InlineData(LedgerBook.Ifrs, "ifrs")]
    [InlineData((LedgerBook)99, "statutory")]
    public void LedgerBooks_ConvertToTheLedgerType(LedgerBook book, string expected) =>
        Assert.Equal(expected, DesktopLedgerBooks.ToLedgerType(book));

    [Theory]
    [InlineData("statutory", LedgerBook.Statutory)]
    [InlineData("tax", LedgerBook.Tax)]
    [InlineData("ifrs", LedgerBook.Ifrs)]
    [InlineData("management", LedgerBook.Statutory)]
    [InlineData(null, LedgerBook.Statutory)]
    public void LedgerBooks_ConvertFromTheLedgerType(string? ledgerType, LedgerBook expected) =>
        Assert.Equal(expected, DesktopLedgerBooks.FromLedgerType(ledgerType));

    [Fact]
    public void LedgerAccounts_LoadTheAccountsWithoutTheDeletedOnes()
    {
        var credit = _store.Posting.Ledger.AddAccount("5000", type: LedgerAccountTypes.Revenue, normalBalance: NormalBalances.Credit);
        var deleted = _store.Posting.Ledger.AddAccount("9000");
        deleted.MarkDeleted(DateTime.UtcNow, by: null);

        var accounts = LedgerAccounts.Load(_store.Posting.Ledger.Accounts);

        Assert.Equal(["1100", "4000", "5000"], accounts.Select(a => a.Code).Order(StringComparer.Ordinal));
        Assert.Equal(-1, accounts.Single(a => a.Id == credit.Id).Sign);
    }

    [Fact]
    public void LedgerAccounts_NullRepository_Throws() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAccounts.Load(null!));

    [Fact]
    public void Registration_AddsTheJournalChainAndTheDesktopServices()
    {
        ServiceCollection services = [];

        var returned = services.AddDesktopLedger();
        _ = services.AddDesktopLedger();

        Assert.Same(services, returned);
        foreach (var type in new[] { typeof(LedgerSourcePoster), typeof(JournalPostingService), typeof(DesktopJournal), typeof(DesktopFiscalCalendar), typeof(LegacyLedgerMigrator), typeof(AccountingCurrency) })
        {
            _ = Assert.Single(services, d => d.ServiceType == type);
        }
    }

    [Fact]
    public void Registration_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => DesktopLedgerRegistration.AddDesktopLedger(null!));

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();
}
