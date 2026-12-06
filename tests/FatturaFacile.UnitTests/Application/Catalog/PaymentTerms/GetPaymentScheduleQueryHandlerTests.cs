// <copyright file="GetPaymentScheduleQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class GetPaymentScheduleQueryHandlerTests
{
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly PaymentTerm _term = new("30", "Thirty");
    private readonly InMemoryRepository<PaymentTerm> _terms;
    private readonly InMemoryRepository<PaymentTermInstallment> _installments;

    public GetPaymentScheduleQueryHandlerTests()
    {
        _terms = new InMemoryRepository<PaymentTerm>(_term);
        _installments = new InMemoryRepository<PaymentTermInstallment>();
        _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithDate_ComputesTheScheduleFromThatDate()
    {
        var query = new GetPaymentScheduleQuery(_term.Id)
        {
            Amount = new Optional<decimal?>(100m),
            Date = new Optional<DateTime?>(new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc)),
        };

        var dto = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.Equal(_term.Id, dto.PaymentTermId);
        Assert.Equal("30", dto.Code);
        Assert.Equal(new DateOnly(2026, 1, 15), dto.BaseDate);
        Assert.Equal(100m, dto.Total);
        var entry = Assert.Single(dto.Installments);
        Assert.Equal(new DateOnly(2026, 2, 14), entry.DueDate);
        Assert.Null(dto.Discount);
    }

    [Fact]
    public async Task Handle_WithoutDate_UsesTheClockAndTheInstallments()
    {
        _installments.Items.Add(new PaymentTermInstallment(_term.Id, null, 1, 50m, 0));
        _installments.Items.Add(new PaymentTermInstallment(_term.Id, null, 2, 50m, 30));
        _installments.Items.Add(new PaymentTermInstallment(Guid.NewGuid(), null, 1, 100m, 5));
        _term.SetDiscount(2m, 10);

        var dto = await CreateHandler().Handle(new GetPaymentScheduleQuery(_term.Id) { Amount = new Optional<decimal?>(200m) }, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 3, 1), dto.BaseDate);
        Assert.Equal([100m, 100m], dto.Installments.Select(i => i.Amount));
        Assert.Equal(4m, dto.Discount!.Amount);
    }

    [Fact]
    public async Task Handle_NullDate_UsesTheClock()
    {
        var query = new GetPaymentScheduleQuery(_term.Id) { Amount = new Optional<decimal?>(10m), Date = new Optional<DateTime?>(null) };

        var dto = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 3, 1), dto.BaseDate);
    }

    [Fact]
    public async Task Handle_UnknownTerm_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new GetPaymentScheduleQuery(id) { Amount = new Optional<decimal?>(1m) }, CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private GetPaymentScheduleQueryHandler CreateHandler() => new(_terms, _installments, _clock.Object);
}
