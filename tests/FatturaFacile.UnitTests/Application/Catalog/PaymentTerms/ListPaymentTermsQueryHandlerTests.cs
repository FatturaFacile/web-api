// <copyright file="ListPaymentTermsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class ListPaymentTermsQueryHandlerTests
{
    private readonly FakeQueryExecutor _executor = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler(new InMemoryRepository<PaymentTerm>(), new InMemoryRepository<PaymentTermInstallment>()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheTermsByNameWithTheirOwnInstallments()
    {
        var zeta = new PaymentTerm("Z", "Zeta");
        var alpha = new PaymentTerm("A", "Alpha");
        var installments = new InMemoryRepository<PaymentTermInstallment>(
            new PaymentTermInstallment(alpha.Id, null, 2, 50m, 60),
            new PaymentTermInstallment(alpha.Id, null, 1, 50m, 30),
            new PaymentTermInstallment(Guid.NewGuid(), null, 1, 100m, 10));

        var result = await CreateHandler(new InMemoryRepository<PaymentTerm>(zeta, alpha), installments).Handle(new ListPaymentTermsQuery(), CancellationToken.None);

        Assert.Equal(["Alpha", "Zeta"], result.Select(t => t.Name));
        Assert.Equal([1, 2], result[0].Installments.Select(i => i.Sequence));
        Assert.Empty(result[1].Installments);
        Assert.Equal(2, _executor.ListCalls);
    }

    [Fact]
    public async Task Handle_NoTerms_ReturnsAnEmptyList()
    {
        var result = await CreateHandler(new InMemoryRepository<PaymentTerm>(), new InMemoryRepository<PaymentTermInstallment>()).Handle(new ListPaymentTermsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    private ListPaymentTermsQueryHandler CreateHandler(InMemoryRepository<PaymentTerm> terms, InMemoryRepository<PaymentTermInstallment> installments) =>
        new(terms, installments, _executor, TestMapper.Create());
}
