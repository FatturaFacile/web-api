// <copyright file="GetPaymentTermQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class GetPaymentTermQueryHandlerTests
{
    private readonly PaymentTerm _term = new("30", "Thirty");
    private readonly InMemoryRepository<PaymentTerm> _terms;
    private readonly InMemoryRepository<PaymentTermInstallment> _installments;

    public GetPaymentTermQueryHandlerTests()
    {
        _terms = new InMemoryRepository<PaymentTerm>(_term);
        _installments = new InMemoryRepository<PaymentTermInstallment>(
            new PaymentTermInstallment(_term.Id, null, 2, 50m, 60),
            new PaymentTermInstallment(_term.Id, null, 1, 50m, 30),
            new PaymentTermInstallment(Guid.NewGuid(), null, 1, 100m, 10));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingTerm_ReturnsTheTermWithItsOrderedInstallments()
    {
        var dto = await CreateHandler().Handle(new GetPaymentTermQuery(_term.Id), CancellationToken.None);

        Assert.Equal(_term.Id, dto.Id);
        Assert.Equal("Thirty", dto.Name);
        Assert.Equal([1, 2], dto.Installments.Select(i => i.Sequence));
        Assert.Equal([30, 60], dto.Installments.Select(i => i.Days));
    }

    [Fact]
    public async Task Handle_UnknownTerm_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new GetPaymentTermQuery(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private GetPaymentTermQueryHandler CreateHandler() => new(_terms, _installments, TestMapper.Create());
}
