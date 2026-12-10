// <copyright file="CpqMarginDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class CpqMarginDocumentTests
{
    private readonly QuotingHarness _harness = new();

    [Fact]
    public async Task Loader_BuildsTheDocumentFromThePricedLinesOnly()
    {
        var quote = _harness.AddQuote();
        var product = Guid.NewGuid();
        _ = _harness.AddLine(quote, "Server", quantity: 2m, price: 100m, cost: 60m, productId: product, order: 1);
        _ = _harness.AddLine(quote, "Setup", price: 50m, cost: 20m, order: 0);
        var note = new CpqQuoteLine(quote.Id, CpqLineTypes.TextNote, "Remark");
        note.AssignTenant(quote.TenantId);
        note.Place(null, 2);
        _harness.Lines.Items.Add(note);

        var document = await _harness.Pricing.Documents.LoadAsync(MarginDocumentTypes.CpqQuote, quote.Id, CancellationToken.None);

        Assert.NotNull(document);
        Assert.Equal(quote.Id, document.Id);
        Assert.Null(document.PriceListId);
        Assert.Equal(new Guid?[] { null, product }, document.Lines.Select(l => l.ProductId));
        Assert.Equal([50m, 100m], document.Lines.Select(l => l.UnitPrice));
        Assert.Equal([20m, 60m], document.Lines.Select(l => l.CostPrice));
    }

    [Fact]
    public async Task Loader_UnknownCpqQuote_ReturnsNull() =>
        Assert.Null(await _harness.Pricing.Documents.LoadAsync(MarginDocumentTypes.CpqQuote, Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public void CpqQuote_IsAKnownMarginDocumentType()
    {
        Assert.Contains(MarginDocumentTypes.CpqQuote, MarginDocumentTypes.All);
        Assert.Equal("cpq_quote", MarginDocumentTypes.CpqQuote);
    }
}
