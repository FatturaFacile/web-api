// <copyright file="VatSettlementPostingServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatSettlementPostingServiceTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task PostAsync_ClearsTheVatAccountsAgainstTheSettlementAccount()
    {
        var settlement = await CalculatedAsync(sale: 1000m, purchase: 500m);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        Assert.Equal((JournalTypes.VatSettlementSource, settlement.Id, new DateOnly(2026, 3, 31), JournalStatuses.Posted), (posted.Entry.SourceDocumentType, posted.Entry.SourceDocumentId, posted.Entry.PostingDate, posted.Entry.Status));
        Assert.Equal(
            [(_harness.OutputVat.Id, 220m, 0m), (_harness.InputVat.Id, 0m, 110m), (_harness.SettlementAccount.Id, 0m, 110m)],
            posted.Lines.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
        Assert.Equal((VatSettlementStatuses.Posted, posted.Entry.Id, _harness.Ledger.UserId), (settlement.Status, settlement.SettlementJournalId, settlement.PostedBy));
    }

    [Fact]
    public async Task PostAsync_ADeductibleExcessDebitsTheSettlementAccount()
    {
        var settlement = await CalculatedAsync(sale: 0m, purchase: 1000m);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        Assert.Equal(
            [(_harness.InputVat.Id, 0m, 220m), (_harness.SettlementAccount.Id, 220m, 0m)],
            posted.Lines.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
    }

    [Fact]
    public async Task PostAsync_AnOutputAccountThatNetsToADebitIsCredited()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleCreditNoteAsync(new DateOnly(2026, 3, 10), 100m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        Assert.Equal(
            [(_harness.OutputVat.Id, 0m, 22m), (_harness.SettlementAccount.Id, 22m, 0m)],
            posted.Lines.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
    }

    [Fact]
    public async Task PostAsync_ASettlementWithNothingToSettleNeedsNoSettlementLine()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 100m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 11), 100m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        Assert.Equal(2, posted.Lines.Count);
    }

    [Fact]
    public async Task PostAsync_RefusesASettlementThatIsNotCalculated()
    {
        var settlement = await CalculatedAsync(sale: 1000m, purchase: 0m);
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.PostAsync(settlement, CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.NotCalculated, error.Code);
    }

    [Fact]
    public async Task PostAsync_WithoutASettlementAccountCreatesTheDefaultOne()
    {
        _ = _harness.Configure(v => v with { SettlementAccountId = null });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        var created = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "2210", StringComparison.Ordinal));
        Assert.Equal(220m, Assert.Single(posted.Lines, l => l.AccountId == created.Id).CreditAmount);
        Assert.Equal(("VAT-2026-03", JournalTypes.Adjusting), (posted.Entry.EntryNumber, posted.Entry.JournalType));
    }

    [Fact]
    public async Task PostAsync_ALedgerThatChangedSinceTheCalculationIsAConflict()
    {
        var settlement = await CalculatedAsync(sale: 1000m, purchase: 500m);
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 20), 100m);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.PostAsync(settlement, CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.LedgerChanged, error.Code);
    }

    [Fact]
    public async Task PostAsync_AFlatRateSettlementBooksTheAdjustmentAndTheForfeitedInputVat()
    {
        _ = _harness.Configure(v => v with { Regime = VatPeriodicities.RegimeNetTaxRate, SssRate1 = 6.2m });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 12), 500m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var posted = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        var adjustment = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "3805", StringComparison.Ordinal));
        var forfeited = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "6575", StringComparison.Ordinal));
        Assert.Equal(
            [(_harness.OutputVat.Id, 220m, 0m), (_harness.InputVat.Id, 0m, 110m), (adjustment.Id, 0m, 144.36m), (forfeited.Id, 110m, 0m), (_harness.SettlementAccount.Id, 0m, 75.64m)],
            posted.Lines.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
    }

    [Fact]
    public async Task PostAsync_RefusesASettlementAccountThatNoLongerExists()
    {
        _ = _harness.Configure(v => v with { SettlementAccountId = Guid.NewGuid() });
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PostAsync(settlement, CancellationToken.None));

        Assert.Contains("settlement_account_id", error.Errors.Keys);
    }

    [Fact]
    public async Task PostAsync_RefusesAPeriodWithoutVat()
    {
        _ = _harness.Configure();
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PostAsync(settlement, CancellationToken.None));

        Assert.Contains("period", error.Errors.Keys);
    }

    [Fact]
    public async Task PostAsync_RefusesAClosedPeriod()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);
        _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 3).Close();

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PostAsync(settlement, CancellationToken.None));

        Assert.Equal(VatSettlementStatuses.Calculated, settlement.Status);
    }

    [Fact]
    public Task PostAsync_RefusesAMissingSettlement() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Posting.PostAsync(null!, CancellationToken.None));

    [Fact]
    public async Task PostAsync_BooksTheQuarterlyInterestWithTheSettlement()
    {
        _ = await PostedQuarterAsync();

        var lines = LinesOf(JournalTypes.VatSettlementSource);

        Assert.Equal((11m, 0m), Assert.Single(lines, l => l.AccountId == _harness.InterestExpense.Id) is var interest ? (interest.DebitAmount, interest.CreditAmount) : default);
        Assert.Equal((0m, 1111m), Assert.Single(lines, l => l.AccountId == _harness.SettlementAccount.Id) is var owed ? (owed.DebitAmount, owed.CreditAmount) : default);
    }

    [Fact]
    public async Task PostAsync_WithoutAnInterestAccountCreatesTheDefaultOne()
    {
        _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Quarterly, InterestExpenseAccountId = null });

        _ = await PostedQuarterAsync(configure: false);

        var created = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "7500", StringComparison.Ordinal));
        Assert.Equal(LedgerAccountTypes.Expense, created.AccountType);
        Assert.Equal(11m, Assert.Single(LinesOf(JournalTypes.VatSettlementSource), l => l.AccountId == created.Id).DebitAmount);
    }

    [Fact]
    public async Task PostAsync_WithoutAnInterestAccountUsesTheExistingDefaultOne()
    {
        var existing = _harness.Ledger.AddAccount("7500", type: LedgerAccountTypes.Expense);
        _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Quarterly, InterestExpenseAccountId = null });

        _ = await PostedQuarterAsync(configure: false);

        Assert.Equal(11m, Assert.Single(LinesOf(JournalTypes.VatSettlementSource), l => l.AccountId == existing.Id).DebitAmount);
        _ = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "7500", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PayAsync_ClearsTheSettlementAccountAgainstTheBank()
    {
        var settlement = await PostedQuarterAsync();

        await _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), _harness.Bank.Id, CancellationToken.None);

        var payment = _harness.Journals.Entries.Items.Single(e => string.Equals(e.SourceDocumentType, JournalTypes.VatSettlementPaymentSource, StringComparison.Ordinal));
        var lines = LinesOf(JournalTypes.VatSettlementPaymentSource).ConvertAll(l => (l.AccountId, l.DebitAmount, l.CreditAmount));
        Assert.Equal([(_harness.SettlementAccount.Id, 1111m, 0m), (_harness.Bank.Id, 0m, 1111m)], lines);
        Assert.Equal((VatSettlementStatuses.Paid, new DateOnly(2026, 4, 16), payment.Id), (settlement.Status, settlement.PaymentDate, settlement.PaymentJournalId));
    }

    [Fact]
    public async Task PayAsync_WithoutABankAccountOnlyMarksTheSettlementPaid()
    {
        var settlement = await PostedQuarterAsync();

        await _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), null, CancellationToken.None);

        Assert.Equal((VatSettlementStatuses.Paid, null), (settlement.Status, settlement.PaymentJournalId));
        Assert.DoesNotContain(_harness.Journals.Entries.Items, e => string.Equals(e.SourceDocumentType, JournalTypes.VatSettlementPaymentSource, StringComparison.Ordinal));
    }

    [Fact]
    public async Task PayAsync_RefusesASettlementWithNothingToPay()
    {
        var settlement = await CalculatedAsync(sale: 0m, purchase: 1000m);
        _ = await _harness.Posting.PostAsync(settlement, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), _harness.Bank.Id, CancellationToken.None));

        Assert.Contains("payable_amount", error.Errors.Keys);
        Assert.Equal(VatSettlementStatuses.Posted, settlement.Status);
    }

    [Fact]
    public async Task PayAsync_RefusesABankAccountThatDoesNotExist()
    {
        var settlement = await PostedQuarterAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), Guid.NewGuid(), CancellationToken.None));

        Assert.Contains("bank_account_id", error.Errors.Keys);
        Assert.Equal(VatSettlementStatuses.Posted, settlement.Status);
    }

    [Fact]
    public async Task PayAsync_RefusesASettlementThatIsNotPosted()
    {
        var settlement = await CalculatedAsync(sale: 1000m, purchase: 0m);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), null, CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.NotPosted, error.Code);
    }

    [Fact]
    public async Task PayAsync_RefusesASettlementAccountThatNoLongerExists()
    {
        var settlement = await PostedQuarterAsync();
        _harness.Ledger.VatSettings.Items.Clear();
        _ = _harness.Configure(v => v with { SettlementAccountId = Guid.NewGuid() });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PayAsync(settlement, new DateOnly(2026, 4, 16), _harness.Bank.Id, CancellationToken.None));

        Assert.Contains("settlement_account_id", error.Errors.Keys);
    }

    [Fact]
    public async Task PayAsync_RefusesADateWithoutAnOpenPeriod()
    {
        var settlement = await PostedQuarterAsync();

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PayAsync(settlement, new DateOnly(2030, 4, 16), _harness.Bank.Id, CancellationToken.None));

        Assert.Equal(VatSettlementStatuses.Posted, settlement.Status);
    }

    [Fact]
    public Task PayAsync_RefusesAMissingSettlement() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Posting.PayAsync(null!, default, null, CancellationToken.None));

    private List<JournalLine> LinesOf(string source)
    {
        var entry = _harness.Journals.Entries.Items.Single(e => string.Equals(e.SourceDocumentType, source, StringComparison.Ordinal));
        return [.. _harness.Journals.Lines.Items.Where(l => l.JournalEntryId == entry.Id).OrderBy(l => l.LineNumber)];
    }

    private async Task<VatSettlement> CalculatedAsync(decimal sale, decimal purchase)
    {
        _ = _harness.Configure();
        if (sale > 0m)
        {
            _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), sale);
        }

        if (purchase > 0m)
        {
            _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 12), purchase);
        }

        return await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);
    }

    private async Task<VatSettlement> PostedQuarterAsync(bool configure = true)
    {
        if (configure)
        {
            _ = _harness.Configure(v => v with { Periodicity = VatPeriodicities.Quarterly });
        }

        _ = await _harness.PostSaleAsync(new DateOnly(2026, 2, 10), 10000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 2, 12), 5000m);
        var settlement = await _harness.Calculation.CalculateAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1 }, CancellationToken.None);
        _ = await _harness.Posting.PostAsync(settlement, CancellationToken.None);
        return settlement;
    }
}
