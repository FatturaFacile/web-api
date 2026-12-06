// <copyright file="SaveUnitOfMeasureCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Units;

public sealed class SaveUnitOfMeasureCommandHandlerTests
{
    private readonly InMemoryRepository<UnitOfMeasure> _units = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheUnit()
    {
        var dto = await CreateHandler().Handle(
            new SaveUnitOfMeasureCommand { Code = new Optional<string?>("kg"), Name = new Optional<string?>("Kilogram") },
            CancellationToken.None);

        var stored = Assert.Single(_units.Added);
        Assert.Equal("kg", stored.Code);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("Kilogram", dto.Name);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithId_UpdatesTheSuppliedFields()
    {
        var unit = new UnitOfMeasure("kg", "Kilogram");
        var handler = CreateHandler(unit);

        var both = await handler.Handle(
            new SaveUnitOfMeasureCommand(unit.Id) { Code = new Optional<string?>("g"), Name = new Optional<string?>("Gram") },
            CancellationToken.None);
        var codeOnly = await handler.Handle(new SaveUnitOfMeasureCommand(unit.Id) { Code = new Optional<string?>("mg") }, CancellationToken.None);
        var nameOnly = await handler.Handle(new SaveUnitOfMeasureCommand(unit.Id) { Name = new Optional<string?>("Milligram") }, CancellationToken.None);

        Assert.Equal(("g", "Gram"), (both.Code, both.Name));
        Assert.Equal(("mg", "Gram"), (codeOnly.Code, codeOnly.Name));
        Assert.Equal(("mg", "Milligram"), (nameOnly.Code, nameOnly.Name));
        Assert.Empty(_units.Added);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveUnitOfMeasureCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private SaveUnitOfMeasureCommandHandler CreateHandler(params UnitOfMeasure[] existing)
    {
        foreach (var unit in existing)
        {
            _units.Items.Add(unit);
        }

        return new SaveUnitOfMeasureCommandHandler(_units, _unitOfWork.Object, TestMapper.Create());
    }
}
