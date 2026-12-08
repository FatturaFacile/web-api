// <copyright file="ValidateSwissVatXmlCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class ValidateSwissVatXmlCommandHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_ReportsTheBusinessErrorsWithoutChangingTheReturn()
    {
        var swissReturn = await _world.CalculateAsync();
        var status = swissReturn.Status;

        var result = await Handler().Handle(new ValidateSwissVatXmlCommand(swissReturn.Id), CancellationToken.None);

        Assert.False(result.Valid);
        Assert.True(result.XsdValid);
        Assert.Single(result.BusinessErrors);
        Assert.Equal(status, swissReturn.Status);
        Assert.Empty(_world.Exports.Items);
    }

    [Fact]
    public async Task Handle_RefusesMissingAndDraftReturns()
    {
        var draft = new SwissVatReturn(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        _world.Returns.Items.Add(draft);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ValidateSwissVatXmlCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new ValidateSwissVatXmlCommand(draft.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    private ValidateSwissVatXmlCommandHandler Handler() => new(_world.Returns, _world.Preparer);
}
