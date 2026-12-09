// <copyright file="WithholdingSettlementPaymentServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementPaymentServiceTests
{
    private static readonly DateOnly PaymentDay = new(2026, 4, 16);
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task PayAsync_WithABankAccountPostsThePaymentEntry()
    {
        var settlement = _harness.AddSettlement();

        await _harness.Payment.PayAsync(settlement, PaymentDay, _harness.Bank.Id, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal((JournalTypes.WithholdingSettlementPaymentSource, settlement.Id, PaymentDay, JournalStatuses.Posted), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.Status));
        var withheld = Assert.Single(_harness.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "2230", StringComparison.Ordinal));
        Assert.Equal(
            [(withheld.Id, 200m, 0m), (_harness.Bank.Id, 0m, 200m)],
            _harness.Journals.Lines.Items.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
        Assert.Equal(("paid", PaymentDay, entry.Id, _harness.Ledger.UserId), (settlement.Status, settlement.PaymentDate, settlement.PaymentJournalId, settlement.PaidBy));
    }

    [Fact]
    public async Task PayAsync_WithoutABankAccountOnlyMarksTheSettlementPaid()
    {
        var settlement = _harness.AddSettlement();

        await _harness.Payment.PayAsync(settlement, PaymentDay, null, CancellationToken.None);

        Assert.Equal(("paid", null), (settlement.Status, settlement.PaymentJournalId));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PayAsync_NothingToPayWithTheF24FormPostsNoEntry()
    {
        var settlement = _harness.AddSettlement(f24Code: null);

        await _harness.Payment.PayAsync(settlement, PaymentDay, _harness.Bank.Id, CancellationToken.None);

        Assert.Equal(("paid", null), (settlement.Status, settlement.PaymentJournalId));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PayAsync_AnUnknownBankAccountIsRefused()
    {
        var settlement = _harness.AddSettlement();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Payment.PayAsync(settlement, PaymentDay, Guid.NewGuid(), CancellationToken.None));

        Assert.Contains("bank_account_id", error.Errors.Keys);
        Assert.Equal("calculated", settlement.Status);
    }

    [Fact]
    public async Task PayAsync_APaidSettlementIsAConflict()
    {
        var settlement = _harness.AddSettlement();
        settlement.MarkPaid(PaymentDay, null, null);

        _ = await Assert.ThrowsAsync<ConflictException>(() => _harness.Payment.PayAsync(settlement, PaymentDay, null, CancellationToken.None));
    }

    [Fact]
    public async Task PayAsync_ADateWithoutAFiscalPeriodIsRefused()
    {
        var settlement = _harness.AddSettlement();

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Payment.PayAsync(settlement, new DateOnly(2035, 4, 16), _harness.Bank.Id, CancellationToken.None));
    }

    [Fact]
    public Task PayAsync_RejectsAMissingSettlement() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Payment.PayAsync(null!, PaymentDay, null, CancellationToken.None));
}
