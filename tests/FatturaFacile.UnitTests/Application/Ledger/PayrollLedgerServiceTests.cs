// <copyright file="PayrollLedgerServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayrollLedgerServiceTests
{
    private const string Payload = /*lang=json,strict*/ """{"year":2026,"month":3,"totals":{"payout_amount":"100"},"amounts_by_code":{"1000":"100"},"kinds":{"1000":"Earning"},"payslip_count":1}""";

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<PayrollLedgerSetting> _settings = new();

    [Fact]
    public async Task RetryAsync_PostsTheRunAsOneEntry()
    {
        Configure();
        var posting = Posting("2026-03-31");

        var result = await Service().RetryAsync(posting, CancellationToken.None);

        var entry = Assert.Single(_harness.Entries.Items);
        Assert.Equal((PayrollPostingStatuses.Posted, entry.Id, null), (result.Status, result.JournalEntryId, result.LastError));
        Assert.Equal(("payroll_run", posting.PayrollRunId, "Payroll 2026-03", JournalStatuses.Posted), (entry.SourceDocumentType, entry.SourceDocumentId, entry.DocumentNumber, entry.Status));
        Assert.StartsWith(PayrollLedgerService.EntryPrefix, entry.EntryNumber, StringComparison.Ordinal);
        Assert.Equal(2, _harness.Lines.Items.Count);
    }

    [Fact]
    public async Task RetryAsync_AnAlreadyPostedRunChangesNothing()
    {
        Configure();
        var posting = Posting("2026-03-31");
        _ = await Service().RetryAsync(posting, CancellationToken.None);

        var again = await Service().RetryAsync(posting, CancellationToken.None);

        Assert.Single(_harness.Entries.Items);
        Assert.Equal(PayrollPostingStatuses.Posted, again.Status);
    }

    [Fact]
    public async Task RetryAsync_RefusesAWithdrawnRun()
    {
        Configure();
        var posting = Posting("2026-03-31");
        var withdrawn = new PayrollLedgerPosting(posting.PayrollRunId, posting.RunDate, "EUR", Payload);
        withdrawn.MarkReversed();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().RetryAsync(withdrawn, CancellationToken.None));

        Assert.Equal("A payroll run in status [reversed] cannot be posted.", PayrollPostingErrors.ReasonOf(error));
    }

    [Fact]
    public async Task RetryAsync_RefusesARunInAForeignCurrency()
    {
        Configure();
        var posting = new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "USD", Payload);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().RetryAsync(posting, CancellationToken.None));

        Assert.Equal("Payroll posting refused: the run is in USD, the accounting currency is EUR.", PayrollPostingErrors.ReasonOf(error));
        Assert.Empty(_harness.Entries.Items);
    }

    [Fact]
    public async Task RetryAsync_RefusesARunWithoutSettings()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().RetryAsync(Posting("2026-03-31"), CancellationToken.None));

        Assert.Contains("configure the salary cost account", PayrollPostingErrors.ReasonOf(error), StringComparison.Ordinal);
    }

    [Fact]
    public async Task RetryAsync_RefusesAnAccountThatNoLongerExists()
    {
        var settings = new PayrollLedgerSetting();
        settings.SetAccount(PayrollAccountFields.SalaryExpense, Guid.NewGuid());
        settings.SetAccount(PayrollAccountFields.EmployeePayable, _harness.Credit.Id);
        _settings.Items.Add(settings);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().RetryAsync(Posting("2026-03-31"), CancellationToken.None));

        Assert.Contains("configure the salary cost account", PayrollPostingErrors.ReasonOf(error), StringComparison.Ordinal);
    }

    [Fact]
    public async Task RetryAsync_ARunWithoutAnOpenPeriodWaits()
    {
        Configure();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().RetryAsync(Posting("2030-03-31"), CancellationToken.None));

        Assert.Contains("fiscal_period", error.Errors.Keys);
        Assert.Empty(_harness.Entries.Items);
    }

    [Fact]
    public async Task RetryAsync_RejectsAMissingPosting() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Service().RetryAsync(null!, CancellationToken.None));

    private static PayrollLedgerPosting Posting(string date) =>
        new(Guid.NewGuid(), DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), "EUR", Payload);

    private void Configure()
    {
        var settings = new PayrollLedgerSetting();
        settings.SetAccount(PayrollAccountFields.SalaryExpense, _harness.Debit.Id);
        settings.SetAccount(PayrollAccountFields.EmployeePayable, _harness.Credit.Id);
        _settings.Items.Add(settings);
    }

    private PayrollLedgerService Service()
    {
        var calendar = new Mock<ITenantCalendar>();
        _ = calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2027, 1, 15));
        return new PayrollLedgerService(_settings, _harness.Ledger.Accounts, _harness.Posting, _harness.Periods, _harness.Currency, _harness.Ledger.ActorService, calendar.Object);
    }
}
