// <copyright file="QuoteBillableLinesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuoteBillableLinesTests
{
    [Fact]
    public void Of_ListsTheKeptBillableLines_AtTheirNetUnitPrice()
    {
        var (quote, optional) = AcceptedQuote(chooseOptional: true);

        var items = QuoteBillableLines.Of(quote);

        Assert.Equal(["Product", "Service", "Optional"], items.Select(i => i.Description));
        Assert.Equal((2m, 45m, 22m, 90m, "EA"), (items[0].Quantity, items[0].UnitPrice, items[0].TaxRate, items[0].Net, items[0].Uom));
        Assert.Equal((1m, 100m, 8.1m), (items[1].Quantity, items[1].UnitPrice, items[1].TaxRate));
        Assert.Equal((40m, 22m), (items[2].Net, items[2].TaxRate));
        Assert.NotEqual(Guid.Empty, optional);
    }

    [Fact]
    public void Of_LeavesOutAnOptionalLineTheCustomerDidNotKeep_AndAQuoteThatWasNeverFrozen()
    {
        var (quote, _) = AcceptedQuote(chooseOptional: false);

        Assert.Equal(["Product", "Service"], QuoteBillableLines.Of(quote).Select(i => i.Description));
        Assert.Empty(QuoteBillableLines.Of(QuotingTestData.Quote()));
        Assert.Throws<ArgumentNullException>(() => QuoteBillableLines.Of(null!));
    }

    [Fact]
    public void DownPayment_BillsThePercentageOfTheNetOfEachVatRate()
    {
        var (quote, _) = AcceptedQuote(chooseOptional: true);

        var lines = QuoteBillableLines.DownPayment(quote, 30m);

        Assert.Equal([new CpqDownPaymentLine("Down payment 30% - quote OFF-2026-00001.01", 30m, 8.1m), new CpqDownPaymentLine("Down payment 30% - quote OFF-2026-00001.01", 39m, 22m)], lines);
        Assert.Throws<ArgumentNullException>(() => QuoteBillableLines.DownPayment(null!, 30m));
    }

    [Fact]
    public void DownPayment_RoundsHalfUpToTheCent()
    {
        var quote = QuotingTestData.Quote();
        var line = QuotingTestData.Line(quote, "Item", price: 10.05m, tax: 0m);
        Freeze(quote, [line]);

        var lines = QuoteBillableLines.DownPayment(quote, 50m);

        Assert.Equal(5.03m, Assert.Single(lines).Amount);
    }

    private static (CpqQuote Quote, Guid Optional) AcceptedQuote(bool chooseOptional)
    {
        var quote = QuotingTestData.Quote();
        var product = QuotingTestData.Line(quote, "Product", quantity: 2m, price: 50m, tax: 22m, discountPercent: 10m);
        var service = QuotingTestData.Line(quote, "Service", price: 100m, tax: 8.1m, order: 1, type: CpqLineTypes.ServiceFixed);
        var note = QuotingTestData.Line(quote, "Note", price: 999m, order: 2, type: CpqLineTypes.TextNote);
        var optional = QuotingTestData.Line(quote, "Optional", price: 40m, tax: 22m, order: 3, mode: CpqSelectionModes.Optional, isDefault: false);
        Freeze(quote, [product, service, note, optional]);
        var selections = chooseOptional ? "{\"" + QuoteJson.ReadSnapshot(quote.FrozenSnapshot!).Lines.Single(l => string.Equals(l.Description, "Optional", StringComparison.Ordinal)).Id + "\":true}" : null;
        quote.Accept(QuotingTestData.Now, selections);
        return (quote, optional.Id);
    }

    private static void Freeze(CpqQuote quote, IReadOnlyList<CpqQuoteLine> lines)
    {
        var snapshot = QuoteSnapshotBuilder.Build(quote, [], lines);
        quote.Issue(QuoteJson.Write(snapshot), QuoteJson.Hash(snapshot), new DateOnly(2026, 7, 1), new string('a', 64), pinHash: null, QuotingTestData.Now.AddDays(10), QuotingTestData.Now);
    }
}
