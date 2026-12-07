// <copyright file="ListSwissVatTaxCodesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class ListSwissVatTaxCodesQueryHandlerTests
{
    [Fact]
    public async Task Handle_OrdersTheCodesByCodeAndStartDay()
    {
        var codes = new InMemoryRepository<SwissVatTaxCode>(Code("S81", 2025), Code("A10", 2024), Code("S81", 2024));

        var rows = await new ListSwissVatTaxCodesQueryHandler(codes).Handle(new ListSwissVatTaxCodesQuery(), CancellationToken.None);

        Assert.Equal([("A10", "2024-01-01"), ("S81", "2024-01-01"), ("S81", "2025-01-01")], rows.Select(r => (r.Code, r.EffectiveFrom)));
    }

    [Fact]
    public async Task Handle_IsEmptyWithoutCodes()
    {
        var rows = await new ListSwissVatTaxCodesQueryHandler(new InMemoryRepository<SwissVatTaxCode>()).Handle(new ListSwissVatTaxCodesQuery(), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new ListSwissVatTaxCodesQueryHandler(new InMemoryRepository<SwissVatTaxCode>()).Handle(null!, CancellationToken.None));

    private static SwissVatTaxCode Code(string number, int year)
    {
        var row = new SwissVatTaxCode(number);
        row.Revise(new SwissVatTaxCodeValues("Name " + number, null, "standard", "none", 8.1m, "303", false, true, null, new DateOnly(year, 1, 1), null, true));
        return row;
    }
}
