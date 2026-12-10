// <copyright file="UpsertPriceIndexRateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.PriceIndices;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

public sealed class UpsertPriceIndexRateCommandHandlerTests
{
    private readonly InMemoryRepository<PriceIndexRate> _rates = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutARateForTheMonth_AddsOne()
    {
        var dto = await CreateHandler().Handle(Command(120.5m, "ISTAT"), CancellationToken.None);

        var added = Assert.Single(_rates.Added);
        Assert.Empty(_rates.Updated);
        Assert.Equal(120.5m, added.IndexValue);
        Assert.Equal("ISTAT", added.SourceReference);
        Assert.Equal(added.Id, dto.Id);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithARateForTheMonth_UpdatesItSoTheRevisionIsPersisted()
    {
        var existing = new PriceIndexRate("istat_foi", "2026-01", 100m);
        _rates.Items.Add(existing);

        var dto = await CreateHandler().Handle(Command(121.25m, null), CancellationToken.None);

        Assert.Empty(_rates.Added);
        Assert.Same(existing, Assert.Single(_rates.Updated));
        Assert.Equal(121.25m, existing.IndexValue);
        Assert.Equal(existing.Id, dto.Id);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static UpsertPriceIndexRateCommand Command(decimal value, string? source) => new()
    {
        IndexType = new Optional<string?>("istat_foi"),
        Period = new Optional<string?>("2026-01"),
        IndexValue = new Optional<decimal?>(value),
        SourceReference = new Optional<string?>(source),
    };

    private UpsertPriceIndexRateCommandHandler CreateHandler() => new(_rates, _unitOfWork.Object);
}
