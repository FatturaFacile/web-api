// <copyright file="PostAccountingTemplateCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostAccountingTemplateCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsTheMinimalPosting() =>
        Assert.Empty(await ErrorsAsync(Valid()));

    [Fact]
    public async Task Validate_AcceptsEveryField() =>
        Assert.Empty(await ErrorsAsync(Valid() with
        {
            FiscalPeriodId = Guid.NewGuid(),
            Description = "March",
            Status = "draft",
            PostToLedgers = ["01", "tax", "ifrs"],
        }));

    [Fact]
    public async Task Validate_RequiresTheAmountAndThePostingDate()
    {
        var errors = await ErrorsAsync(new PostAccountingTemplateCommand(Guid.NewGuid(), "en"));

        Assert.Equal(["amount", "posting_date"], errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownFiscalPeriod()
    {
        var period = Guid.NewGuid();
        _harness.References.Setup(r => r.FiscalPeriodExistsAsync(period, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        Assert.Equal(["fiscal_period_id"], await ErrorsAsync(Valid() with { FiscalPeriodId = period }));
    }

    [Fact]
    public async Task Validate_LimitsTheDescription() =>
        Assert.Equal(["description"], await ErrorsAsync(Valid() with { Description = new string('x', 501) }));

    [Fact]
    public async Task Validate_AcceptsOnlyDraftAndPosted() =>
        Assert.Equal(["status"], await ErrorsAsync(Valid() with { Status = "approved" }));

    [Fact]
    public async Task Validate_ChecksTheLedgerBooks()
    {
        Assert.Equal(["post_to_ledgers"], await ErrorsAsync(Valid() with { PostToLedgers = ["01", "02", "03", "tax"] }));
        Assert.Equal(["post_to_ledgers.1"], await ErrorsAsync(Valid() with { PostToLedgers = ["01", "99"] }));
    }

    [Fact]
    public void Constructor_RejectsNullReferences() =>
        Assert.Throws<ArgumentNullException>(() => new PostAccountingTemplateCommandValidator(null!));

    private static PostAccountingTemplateCommand Valid() => new(Guid.NewGuid(), "en")
    {
        Amount = 10m,
        PostingDate = new DateOnly(2026, 1, 31),
    };

    private async Task<IReadOnlyList<string>> ErrorsAsync(PostAccountingTemplateCommand command)
    {
        var result = await new PostAccountingTemplateCommandValidator(_harness.References.Object).ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
