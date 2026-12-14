// <copyright file="QuoteSnapshotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuoteSnapshotTests
{
    [Fact]
    public void Build_OrdersTheRows_KeepsTheirOrigins_AndPricesTheDefaultSelection()
    {
        var quote = QuotingTestData.Quote();
        var late = QuotingTestData.Section(quote, "Late", order: 1);
        var early = QuotingTestData.Section(quote, "Early", discount: 10m, order: 0);
        var origin = Guid.NewGuid();
        early.SetOrigin(origin);
        var second = QuotingTestData.Line(quote, "Second", price: 20m, tax: 22m, sectionId: late.Id, order: 1);
        var first = QuotingTestData.Line(quote, "First", price: 100m, cost: 40m, tax: 22m, sectionId: early.Id, order: 0);
        var optional = QuotingTestData.Line(quote, "Optional", price: 5m, order: 2, mode: CpqSelectionModes.Optional, isDefault: false);

        var snapshot = QuoteSnapshotBuilder.Build(quote, [late, early], [second, first, optional]);

        Assert.Equal(["Early", "Late"], snapshot.Sections.Select(s => s.Title));
        Assert.Equal((origin, early.Id), (snapshot.Sections[0].OriginId, snapshot.Sections[0].Id));
        Assert.Equal(late.Id, snapshot.Sections[1].OriginId);
        Assert.Equal(["First", "Second", "Optional"], snapshot.Lines.Select(l => l.Description));
        Assert.Equal((origin, first.Id), (snapshot.Lines[0].SectionOriginId, snapshot.Lines[0].OriginId));
        Assert.Equal((110m, 24.2m, 134.2m, 134.2m), (snapshot.Totals.Net, snapshot.Totals.Tax, snapshot.Totals.Gross, snapshot.Totals.Payable));
        Assert.Equal(40m, snapshot.Totals.Cost);
        Assert.Equal([new QuoteTaxBreakdown(22m, 110m, 24.2m)], snapshot.TaxBreakdown);
        Assert.Equal(("OFF-2026-00001.01", "EUR", "IT"), (snapshot.Header.QuoteNumber, snapshot.Header.Currency, snapshot.Header.Jurisdiction));
    }

    [Fact]
    public void RoundingStep_IsFiveRappenOnlyForSwissFrancQuotes()
    {
        Assert.Equal(0.05m, QuoteSnapshotBuilder.RoundingStep(QuotingTestData.Quote("CH", "CHF")));
        Assert.Equal(0m, QuoteSnapshotBuilder.RoundingStep(QuotingTestData.Quote("CH", "EUR")));
        Assert.Equal(0m, QuoteSnapshotBuilder.RoundingStep(QuotingTestData.Quote("IT", "CHF")));
        Assert.Throws<ArgumentNullException>(() => QuoteSnapshotBuilder.RoundingStep(null!));
    }

    [Fact]
    public void Build_RoundsASwissTotalToTheCashStep_AndReadsTheAddresses()
    {
        var quote = QuotingTestData.Quote("CH", "CHF");
        quote.SetHeader(quote.ToHeader() with { BillingAddress = /*lang=json,strict*/ "{\"city\":\"Lugano\"}", ValidUntil = new DateOnly(2026, 7, 1) });
        var line = QuotingTestData.Line(quote, "Item", price: 100.03m);

        var snapshot = QuoteSnapshotBuilder.Build(quote, [], [line]);

        Assert.Equal((100.05m, 0.02m), (snapshot.Totals.Payable, snapshot.Totals.Rounding));
        Assert.Equal("Lugano", snapshot.Header.BillingAddress!.Value.GetProperty("city").GetString());
        Assert.Null(snapshot.Header.ShippingAddress);
        Assert.Equal("2026-07-01", snapshot.Header.ValidUntil);
    }

    [Fact]
    public void Build_RefusesMissingArguments()
    {
        var quote = QuotingTestData.Quote();
        Assert.Throws<ArgumentNullException>(() => QuoteSnapshotBuilder.Build(null!, [], []));
        Assert.Throws<ArgumentNullException>(() => QuoteSnapshotBuilder.Build(quote, null!, []));
        Assert.Throws<ArgumentNullException>(() => QuoteSnapshotBuilder.Build(quote, [], null!));
    }

    [Fact]
    public void Snapshot_SurvivesAJsonRoundTrip_WithTheSameHash()
    {
        var quote = QuotingTestData.Quote();
        var line = QuotingTestData.Line(quote, "Tiered", quantity: 6m, price: 10m, tiers: /*lang=json,strict*/ "[{\"min_qty\":5,\"unit_price\":8}]");
        var snapshot = QuoteSnapshotBuilder.Build(quote, [], [line]);

        var json = QuoteJson.Write(snapshot);
        var read = QuoteJson.ReadSnapshot(json);

        Assert.Equal(QuoteJson.Hash(snapshot), QuoteJson.Hash(read));
        Assert.Equal([new QuoteTierPrice(5m, 8m)], read.Lines[0].TierPrices);
        Assert.Equal(48m, read.Totals.Net);
        Assert.Contains("\"unit_price\":10", json, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => QuoteJson.ReadSnapshot(null!));
        Assert.Throws<JsonException>(() => QuoteJson.ReadSnapshot("{"));
    }

    [Fact]
    public void Hash_IgnoresThePropertyOrder_AndFollowsTheValues()
    {
        var one = QuoteJson.Hash(new { b = 1, a = new { y = 2, x = new[] { 3, 1 } } });
        var same = QuoteJson.Hash(new { a = new { x = new[] { 3, 1 }, y = 2 }, b = 1 });
        var other = QuoteJson.Hash(new { a = new { x = new[] { 1, 3 }, y = 2 }, b = 1 });

        Assert.Equal(one, same);
        Assert.NotEqual(one, other);
        Assert.Matches("^[a-f0-9]{64}$", one);
        Assert.Matches("^[a-f0-9]{64}$", QuoteJson.Hash<string?>(null));
    }

    [Fact]
    public void ReadTiers_AndReadSelections_AreLenient()
    {
        var line = Guid.NewGuid();
        var other = Guid.NewGuid();

        Assert.Empty(QuoteJson.ReadTiers(null));
        Assert.Empty(QuoteJson.ReadTiers(" "));
        Assert.Equal([new QuoteTierPrice(1m, 2m)], QuoteJson.ReadTiers(/*lang=json,strict*/ "[{\"min_qty\":1,\"unit_price\":2}]"));
        Assert.Empty(QuoteJson.ReadTiers("null"));
        Assert.Empty(QuoteJson.ReadSelections(null));
        Assert.Empty(QuoteJson.ReadSelections("[true]"));
        var selections = QuoteJson.ReadSelections($"{{\"{line}\":true,\"{other}\":false,\"{Guid.NewGuid()}\":\"yes\",\"nope\":true}}");
        Assert.Equal(2, selections.Count);
        Assert.True(selections[line]);
        Assert.False(selections[other]);
    }

    [Fact]
    public void ToElement_WritesSnakeCaseNames()
    {
        var element = QuoteJson.ToElement(new QuoteTierPrice(3m, 4m));

        Assert.Equal((3m, 4m), (element.GetProperty("min_qty").GetDecimal(), element.GetProperty("unit_price").GetDecimal()));
        Assert.Equal(/*lang=json,strict*/ "{\"min_qty\":3,\"unit_price\":4}", QuoteJson.Write(new QuoteTierPrice(3m, 4m)));
    }
}
