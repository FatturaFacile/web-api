// <copyright file="ExcludeBezugsteuerEntryCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class ExcludeBezugsteuerEntryCommandHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_ExcludesAnEntry()
    {
        var entry = _world.AddEntry(new DateOnly(2026, 2, 1));

        var dto = await Handler().Handle(new ExcludeBezugsteuerEntryCommand(entry.Id), CancellationToken.None);

        Assert.Equal("excluded", dto.Status);
        Assert.Null(dto.ConfirmedAt);
        _world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesMissingAndDeclaredEntries()
    {
        var entry = _world.AddEntry(new DateOnly(2026, 2, 1));
        entry.MarkDeclared();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExcludeBezugsteuerEntryCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new ExcludeBezugsteuerEntryCommand(entry.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
        Assert.Equal("declared", entry.Status);
    }

    private ExcludeBezugsteuerEntryCommandHandler Handler() => new(_world.Entries, _world.UnitOfWork.Object);
}
