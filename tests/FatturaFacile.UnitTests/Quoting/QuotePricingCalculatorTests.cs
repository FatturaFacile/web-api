// <copyright file="QuotePricingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuotePricingCalculatorTests
{
    private static readonly IReadOnlyDictionary<Guid, bool> NoSelections = new Dictionary<Guid, bool>();

    [Fact]
    public void Calculate_PricesAMandatoryLine_WithTaxCostAndMargin()
    {
        var line = Line(quantity: 2m, price: 100m, cost: 60m, tax: 22m);

        var result = QuotePricingCalculator.Calculate([], [line], NoSelections, 0m, 0m);

        Assert.Equal((200m, 44m, 244m, 244m, 0m, 120m, 80m, 40m), (result.Totals.Net, result.Totals.Tax, result.Totals.Gross, result.Totals.Payable, result.Totals.Rounding, result.Totals.Cost, result.Totals.Margin, result.Totals.MarginPercent));
        var priced = result.Lines[line.Id];
        Assert.Equal((true, 100m, 200m, 0m, 200m, 22m), (priced.Included, priced.UnitPrice, priced.ListTotal, priced.Discount, priced.Net, priced.TaxRate));
        Assert.Equal([new QuoteTaxBreakdown(22m, 200m, 44m)], result.TaxBreakdown);
    }

    [Fact]
    public void Calculate_AppliesTheLinePercentAndFixedDiscount()
    {
        var line = Line(price: 100m, discountPercent: 10m, discountFixed: 5m);

        var result = QuotePricingCalculator.Calculate([], [line], NoSelections, 0m, 0m);

        Assert.Equal(85m, result.Lines[line.Id].Net);
        Assert.Equal(15m, result.Lines[line.Id].Discount);
    }

    [Fact]
    public void Calculate_ChainsTheSectionAndTheHeaderDiscounts()
    {
        var section = new QuoteSnapshotSection(Guid.NewGuid(), Guid.NewGuid(), "Section", null, false, 10m);
        var inside = Line(price: 100m, sectionId: section.Id);
        var outside = Line(price: 100m);

        var result = QuotePricingCalculator.Calculate([section], [inside, outside], NoSelections, 10m, 0m);

        Assert.Equal(81m, result.Lines[inside.Id].Net);
        Assert.Equal(90m, result.Lines[outside.Id].Net);
        Assert.Equal(81m, result.SectionSubtotals[section.Id]);
    }

    [Fact]
    public void Calculate_NeverGoesBelowZero_AndIgnoresALineWithoutQuantity()
    {
        var free = Line(price: 10m, discountFixed: 50m);
        var empty = Line(quantity: 0m, price: 99m);

        var result = QuotePricingCalculator.Calculate([], [free, empty], NoSelections, 0m, 0m);

        Assert.Equal(0m, result.Lines[free.Id].Net);
        Assert.Equal(0m, result.Lines[empty.Id].Net);
        Assert.Null(result.Totals.MarginPercent);
    }

    [Fact]
    public void Calculate_UsesTheBestVolumeTier()
    {
        IReadOnlyList<QuoteTierPrice> tiers = [new(5m, 90m), new(10m, 80m)];
        var below = Line(quantity: 3m, price: 100m, tiers: tiers);
        var middle = Line(quantity: 7m, price: 100m, tiers: tiers);
        var top = Line(quantity: 10m, price: 100m, tiers: tiers);

        var result = QuotePricingCalculator.Calculate([], [below, middle, top], NoSelections, 0m, 0m);

        Assert.Equal((100m, 90m, 80m), (result.Lines[below.Id].UnitPrice, result.Lines[middle.Id].UnitPrice, result.Lines[top.Id].UnitPrice));
        Assert.Equal((300m, 630m, 800m), (result.Lines[below.Id].Net, result.Lines[middle.Id].Net, result.Lines[top.Id].Net));
    }

    [Fact]
    public void Calculate_FollowsTheDefaultOfAnOptionalLine_UnlessTheCustomerChooses()
    {
        var off = Line(mode: CpqSelectionModes.Optional, isDefault: false, price: 10m);
        var on = Line(mode: CpqSelectionModes.Optional, isDefault: true, price: 20m);

        var byDefault = QuotePricingCalculator.Calculate([], [off, on], NoSelections, 0m, 0m);
        var chosen = QuotePricingCalculator.Calculate([], [off, on], new Dictionary<Guid, bool> { [off.Id] = true, [on.Id] = false }, 0m, 0m);

        Assert.Equal((false, true), (byDefault.Lines[off.Id].Included, byDefault.Lines[on.Id].Included));
        Assert.Equal(20m, byDefault.Totals.Net);
        Assert.Equal((true, false), (chosen.Lines[off.Id].Included, chosen.Lines[on.Id].Included));
        Assert.Equal(10m, chosen.Totals.Net);
    }

    [Fact]
    public void ResolveIncluded_KeepsExactlyOneAlternativeOfEachGroup()
    {
        var first = Line(mode: CpqSelectionModes.AlternativeGroup, group: "g", isDefault: false);
        var second = Line(mode: CpqSelectionModes.AlternativeGroup, group: "g", isDefault: true);
        var third = Line(mode: CpqSelectionModes.AlternativeGroup, group: "g", isDefault: false);
        var other = Line(mode: CpqSelectionModes.AlternativeGroup, group: null, isDefault: false);
        var another = Line(mode: CpqSelectionModes.AlternativeGroup, group: null, isDefault: false);

        var byDefault = QuotePricingCalculator.ResolveIncluded([first, second, third, other, another], NoSelections);
        var chosen = QuotePricingCalculator.ResolveIncluded([first, second, third], new Dictionary<Guid, bool> { [third.Id] = true });
        var ignored = QuotePricingCalculator.ResolveIncluded([first, second, third], new Dictionary<Guid, bool> { [third.Id] = false });

        Assert.Equal([false, true, false], (bool[])[byDefault[first.Id], byDefault[second.Id], byDefault[third.Id]]);
        Assert.Equal([true, false], (bool[])[byDefault[other.Id], byDefault[another.Id]]);
        Assert.Equal([false, false, true], (bool[])[chosen[first.Id], chosen[second.Id], chosen[third.Id]]);
        Assert.True(ignored[second.Id]);
    }

    [Fact]
    public void Calculate_RoundsThePayableTotalToTheCashStep()
    {
        var line = Line(price: 100.03m);

        var result = QuotePricingCalculator.Calculate([], [line], NoSelections, 0m, 0.05m);

        Assert.Equal((100.03m, 100.05m, 0.02m), (result.Totals.Gross, result.Totals.Payable, result.Totals.Rounding));
    }

    [Fact]
    public void Calculate_GroupsTheTaxByRate_InAscendingOrder()
    {
        var high = Line(price: 100m, tax: 22m);
        var low = Line(price: 50m, tax: 4m);
        var same = Line(price: 100m, tax: 22m);

        var result = QuotePricingCalculator.Calculate([], [high, low, same], NoSelections, 0m, 0m);

        Assert.Equal([new QuoteTaxBreakdown(4m, 50m, 2m), new QuoteTaxBreakdown(22m, 200m, 44m)], result.TaxBreakdown);
        Assert.Equal((250m, 46m, 296m), (result.Totals.Net, result.Totals.Tax, result.Totals.Gross));
    }

    [Fact]
    public void Calculate_NotesCarryNoPrice_AndSubtotalsShowTheRunningTotalOfTheirSection()
    {
        var section = new QuoteSnapshotSection(Guid.NewGuid(), Guid.NewGuid(), "Section", null, false, 0m);
        var note = Line(type: CpqLineTypes.TextNote, price: 500m, sectionId: section.Id);
        var first = Line(price: 30m, sectionId: section.Id);
        var subtotal = Line(type: CpqLineTypes.Subtotal, sectionId: section.Id);
        var second = Line(price: 20m, sectionId: section.Id);

        var result = QuotePricingCalculator.Calculate([section], [note, first, subtotal, second], NoSelections, 0m, 0m);

        Assert.Equal((true, 0m), (result.Lines[note.Id].Included, result.Lines[note.Id].Net));
        Assert.Equal(30m, result.Lines[subtotal.Id].RunningSubtotal);
        Assert.Equal(50m, result.Totals.Net);
        Assert.Equal(50m, result.SectionSubtotals[section.Id]);
    }

    [Fact]
    public void Calculate_RoundsHalfAwayFromZero()
    {
        var line = Line(quantity: 3m, price: 0.335m, tax: 8.1m);

        var result = QuotePricingCalculator.Calculate([], [line], NoSelections, 0m, 0m);

        Assert.Equal(1.01m, result.Totals.Net);
        Assert.Equal(0.08m, result.Totals.Tax);
    }

    [Fact]
    public void Calculate_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => QuotePricingCalculator.Calculate(null!, [], NoSelections, 0m, 0m));
        Assert.Throws<ArgumentNullException>(() => QuotePricingCalculator.Calculate([], null!, NoSelections, 0m, 0m));
        Assert.Throws<ArgumentNullException>(() => QuotePricingCalculator.Calculate([], [], null!, 0m, 0m));
        Assert.Throws<ArgumentNullException>(() => QuotePricingCalculator.ResolveIncluded(null!, NoSelections));
        Assert.Throws<ArgumentNullException>(() => QuotePricingCalculator.ResolveIncluded([], null!));
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder with optional parameters.")]
    internal static QuoteSnapshotLine Line(
        string type = CpqLineTypes.Product,
        string mode = CpqSelectionModes.Mandatory,
        string? group = null,
        bool isDefault = true,
        decimal quantity = 1m,
        decimal price = 0m,
        decimal cost = 0m,
        decimal discountPercent = 0m,
        decimal discountFixed = 0m,
        IReadOnlyList<QuoteTierPrice>? tiers = null,
        decimal tax = 0m,
        Guid? sectionId = null)
    {
        var id = Guid.NewGuid();
        return new QuoteSnapshotLine(id, id, sectionId, sectionId, type, mode, group, isDefault, null, "Line " + id.ToString("N")[..4], null, null, null, quantity, price, cost, discountPercent, discountFixed, tiers, tax, null);
    }
}
