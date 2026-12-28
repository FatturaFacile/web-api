// <copyright file="ListVatCodeOptionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListVatCodeOptionsQueryHandlerTests
{
    private readonly InMemoryRepository<LedgerVatCode> _codes = new();

    [Fact]
    public async Task Handle_ListsTheUsableCodesByCode()
    {
        var retired = new LedgerVatCode("IT-04", null, "IT", 4m);
        retired.SetActive(false);
        _codes.Items.Add(new LedgerVatCode("IT-22", "Ordinary", "IT", 22m));
        _codes.Items.Add(retired);
        _codes.Items.Add(new LedgerVatCode("IT-10", null, "IT", 10m));

        var options = await new ListVatCodeOptionsQueryHandler(_codes).Handle(new ListVatCodeOptionsQuery(), CancellationToken.None);

        Assert.Equal([("IT-10", null, 10m), ("IT-22", "Ordinary", 22m)], options.Select(o => (o.Code, o.Name, o.Rate)));
        Assert.All(options, o => Assert.NotEqual(Guid.Empty, o.Id));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new ListVatCodeOptionsQueryHandler(_codes).Handle(null!, CancellationToken.None));
}
