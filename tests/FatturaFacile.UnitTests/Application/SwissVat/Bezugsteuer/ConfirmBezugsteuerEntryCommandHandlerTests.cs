// <copyright file="ConfirmBezugsteuerEntryCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class ConfirmBezugsteuerEntryCommandHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_ConfirmsADetectedEntry()
    {
        var entry = _world.AddEntry(new DateOnly(2026, 2, 1), confirmed: false);
        _world.User.SetupGet(u => u.UserId).Returns(Guid.NewGuid());

        var dto = await Handler().Handle(new ConfirmBezugsteuerEntryCommand(entry.Id), CancellationToken.None);

        Assert.Equal("confirmed", dto.Status);
        Assert.Equal(_world.User.Object.UserId, entry.ConfirmedBy);
        _world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MissingEntry_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ConfirmBezugsteuerEntryCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.BezugsteuerNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_DeclaredEntry_IsAConflict()
    {
        var entry = _world.AddEntry(new DateOnly(2026, 2, 1));
        entry.MarkDeclared();

        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new ConfirmBezugsteuerEntryCommand(entry.Id), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.BezugsteuerDeclared, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    private ConfirmBezugsteuerEntryCommandHandler Handler() => new(_world.Entries, _world.User.Object, _world.Clock.Object, _world.UnitOfWork.Object);
}
