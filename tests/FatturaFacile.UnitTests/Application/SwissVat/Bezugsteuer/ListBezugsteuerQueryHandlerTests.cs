// <copyright file="ListBezugsteuerQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class ListBezugsteuerQueryHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_FiltersByStatusAndDatesNewestFirst()
    {
        _ = _world.AddEntry(new DateOnly(2026, 1, 1));
        _ = _world.AddEntry(new DateOnly(2026, 2, 1), confirmed: false);
        _ = _world.AddEntry(new DateOnly(2026, 3, 1));
        var handler = new ListBezugsteuerQueryHandler(_world.Entries);

        var all = await handler.Handle(new ListBezugsteuerQuery(), CancellationToken.None);
        var confirmed = await handler.Handle(new ListBezugsteuerQuery("confirmed"), CancellationToken.None);
        var february = await handler.Handle(new ListBezugsteuerQuery(null, new DateOnly(2026, 1, 2), new DateOnly(2026, 2, 28)), CancellationToken.None);

        Assert.Equal(["2026-03-01", "2026-02-01", "2026-01-01"], all.Select(e => e.InvoiceDate));
        Assert.Equal(["2026-03-01", "2026-01-01"], confirmed.Select(e => e.InvoiceDate));
        Assert.Equal(["2026-02-01"], february.Select(e => e.InvoiceDate));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
