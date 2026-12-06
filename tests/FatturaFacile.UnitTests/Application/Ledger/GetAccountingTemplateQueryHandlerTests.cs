// <copyright file="GetAccountingTemplateQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccountingTemplateQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsTheTemplateEvenWhenItIsInactive()
    {
        var template = _harness.AddTemplate("OFF", _harness.Tenant.Id);
        template.Apply(LedgerHarness.TemplateValues("OFF") with { IsActive = false });

        var dto = await CreateHandler().Handle(new GetAccountingTemplateQuery(template.Id, "de-CH"), CancellationToken.None);

        Assert.Equal(("OFF", "Name OFF", false), (dto.Code, dto.Name, dto.IsActive));
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownTemplate()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new GetAccountingTemplateQuery(Guid.NewGuid(), "en"), CancellationToken.None));

        Assert.Equal(AccountingTemplateErrors.NotFound, error.Code);
    }

    private GetAccountingTemplateQueryHandler CreateHandler() => new(_harness.AccountingTemplates);
}
