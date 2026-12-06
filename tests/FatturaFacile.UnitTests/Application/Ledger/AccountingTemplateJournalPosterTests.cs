// <copyright file="AccountingTemplateJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountingTemplateJournalPosterTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly AccountingTemplateJournalPoster _poster;

    public AccountingTemplateJournalPosterTests()
    {
        _poster = new AccountingTemplateJournalPoster(_harness.Manual, _harness.Periods);
    }

    [Fact]
    public async Task PostAsync_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _poster.PostAsync(null!, CancellationToken.None));

    [Fact]
    public async Task PostAsync_PostsTheTemplateLinesAsAJournalLinkedToTheTemplate()
    {
        var template = _harness.Ledger.AddTemplate("T", _harness.Ledger.Tenant.Id);

        var dto = await _poster.PostAsync(Request(template, status: JournalStatuses.Posted), CancellationToken.None);

        Assert.Equal((JournalStatuses.Posted, "March interest", JournalTypes.AccountingTemplateSource, template.Id, 2), (dto.Status, dto.Description, dto.SourceDocumentType, dto.SourceDocumentId, dto.Lines.Count));
        Assert.Equal(_harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3).Id, dto.FiscalPeriodId);
        Assert.Equal((12.5d, 0d), (dto.Lines[0].DebitAmount, dto.Lines[0].CreditAmount));
    }

    [Fact]
    public async Task PostAsync_KeepsAGivenPeriodAndWritesTheOtherBooks()
    {
        var template = _harness.Ledger.AddTemplate("T", _harness.Ledger.Tenant.Id);
        var period = _harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3);

        var dto = await _poster.PostAsync(Request(template, JournalStatuses.Draft, period.Id, ["tax"]), CancellationToken.None);

        Assert.Equal((JournalStatuses.Draft, period.Id), (dto.Status, dto.FiscalPeriodId));
        Assert.Equal(2, _harness.Entries.Items.Count);
    }

    private AccountingTemplateJournalRequest Request(AccountingTemplate template, string status, Guid? period = null, IReadOnlyList<string>? ledgers = null) =>
        new(
            template,
            March,
            period,
            "March interest",
            status,
            ledgers ?? [],
            [
                new AccountingTemplatePreviewLineDto(1, _harness.Debit.Id, "1100", "Account 1100", "12.50", "0.00", "Interest", null, 1),
                new AccountingTemplatePreviewLineDto(2, _harness.Credit.Id, "4000", "Account 4000", "0.00", "12.50", null, null, 2),
            ]);
}
