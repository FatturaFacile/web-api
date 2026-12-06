// <copyright file="DeleteAccountingTemplateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteAccountingTemplateCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_RemovesATemplateOfTheTenant()
    {
        var template = _harness.AddTemplate("OWN", _harness.Tenant.Id);

        var deleted = await CreateHandler().Handle(new DeleteAccountingTemplateCommand(template.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_harness.AccountingTemplates.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesAGlobalTemplate()
    {
        var template = _harness.AddTemplate("GLOBAL", tenantId: null);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new DeleteAccountingTemplateCommand(template.Id), CancellationToken.None));

        Assert.Equal(AccountingTemplateErrors.SystemReadonly, error.Code);
        Assert.Single(_harness.AccountingTemplates.Items);
    }

    [Fact]
    public Task Handle_RefusesASystemTemplateOfATenant()
    {
        var template = _harness.AddTemplate("SYSTEM", _harness.Tenant.Id, system: true);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new DeleteAccountingTemplateCommand(template.Id), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsAnUnknownTemplate() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeleteAccountingTemplateCommand(Guid.NewGuid()), CancellationToken.None));

    private DeleteAccountingTemplateCommandHandler CreateHandler() => new(_harness.AccountingTemplates, _harness.UnitOfWork.Object);
}
