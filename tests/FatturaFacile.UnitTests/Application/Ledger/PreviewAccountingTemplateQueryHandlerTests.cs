// <copyright file="PreviewAccountingTemplateQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewAccountingTemplateQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_PreviewsTheTemplateWithoutWritingAnything()
    {
        _ = _harness.AddAccount("6000", type: LedgerAccountTypes.Expense);
        _ = _harness.AddAccount("2000", type: LedgerAccountTypes.Liability);
        var template = _harness.AddTemplate("T", _harness.Tenant.Id, withRate: false);
        var query = new PreviewAccountingTemplateQuery(template.Id)
        {
            Amount = 25m,
            Accounts = new Dictionary<string, string?>(StringComparer.Ordinal) { ["expense"] = "6000", ["payable"] = "2000" },
        };

        var preview = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.True(preview.IsBalanced);
        Assert.Equal("25.0000", preview.TotalDebit);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownTemplate()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new PreviewAccountingTemplateQuery(Guid.NewGuid()) { Amount = 1m }, CancellationToken.None));

        Assert.Equal(AccountingTemplateErrors.NotFound, error.Code);
    }

    private PreviewAccountingTemplateQueryHandler CreateHandler() => new(_harness.AccountingTemplates, _harness.Engine);
}
