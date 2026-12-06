// <copyright file="PostAccountingTemplateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostAccountingTemplateCommandHandlerTests
{
    private static readonly DateOnly PostingDate = new(2026, 3, 31);

    private readonly LedgerHarness _harness = new();
    private AccountingTemplateJournalRequest? _sent;

    public PostAccountingTemplateCommandHandlerTests()
    {
        _ = _harness.AddAccount("6000", type: LedgerAccountTypes.Expense);
        _ = _harness.AddAccount("2000", type: LedgerAccountTypes.Liability);
        _ = _harness.AddAccount("2200", type: LedgerAccountTypes.Liability);
        _harness.Poster
            .Setup(p => p.PostAsync(It.IsAny<AccountingTemplateJournalRequest>(), It.IsAny<CancellationToken>()))
            .Callback<AccountingTemplateJournalRequest, CancellationToken>((request, _) => _sent = request)
            .ReturnsAsync(JournalDto.From(new JournalEntry(Guid.NewGuid(), "JE-1", PostingDate, PostingDate, "journal", JournalTypes.StatutoryLedger, JournalTypes.Standard), []));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_HandsTheBalancedJournalToThePoster()
    {
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);
        var period = Guid.NewGuid();

        var journal = await CreateHandler().Handle(Command(template.Id) with { FiscalPeriodId = period, Description = "March", Status = "draft", PostToLedgers = ["02"] }, CancellationToken.None);

        Assert.Equal(JournalStatuses.Draft, journal.Status);
        Assert.NotNull(_sent);
        Assert.Equal((template, PostingDate, period, "March", "draft"), (_sent.Template, _sent.PostingDate, _sent.FiscalPeriodId, _sent.Description, _sent.Status));
        Assert.Equal(["02"], _sent.PostToLedgers);
        Assert.Equal(3, _sent.Lines.Count);
    }

    [Fact]
    public async Task Handle_DefaultsTheDescriptionTheStatusAndTheLedgers()
    {
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        _ = await CreateHandler().Handle(Command(template.Id) with { Description = " " }, CancellationToken.None);

        Assert.NotNull(_sent);
        Assert.Equal(("Nome T", "posted"), (_sent.Description, _sent.Status));
        Assert.Null(_sent.FiscalPeriodId);
        Assert.Empty(_sent.PostToLedgers);
    }

    [Fact]
    public async Task Handle_RefusesLinesThatDoNotBalance()
    {
        var template = new AccountingTemplate("SKEWED");
        template.Apply(LedgerHarness.TemplateValues("SKEWED") with { Lines = [new("$expense", "debit", "amount"), new("$payable", "credit", "tax")] });
        _harness.AccountingTemplates.Items.Add(template);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateHandler().Handle(Command(template.Id), CancellationToken.None));

        Assert.Contains("amount", error.Errors.Keys);
        _harness.Poster.Verify(p => p.PostAsync(It.IsAny<AccountingTemplateJournalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownTemplate()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(Command(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(AccountingTemplateErrors.NotFound, error.Code);
    }

    private static PostAccountingTemplateCommand Command(Guid id) => new(id, "it-CH")
    {
        Amount = 100m,
        TaxRate = 22m,
        Accounts = new Dictionary<string, string?>(StringComparer.Ordinal) { ["expense"] = "6000", ["payable"] = "2000" },
        PostingDate = PostingDate,
    };

    private PostAccountingTemplateCommandHandler CreateHandler() => new(_harness.AccountingTemplates, _harness.Engine, _harness.Poster.Object);
}
