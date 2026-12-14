// <copyright file="QuoteRevisionDifferTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteRevisionDifferTests
{
    private readonly Quote _first = SalesFixtures.Quote("QT-1");

    [Fact]
    public void Compare_ReportsAddedRemovedAndModifiedLines()
    {
        var second = Revision();
        QuoteItem[] before = [Item(_first, "Keep"), Item(_first, "Gone"), Item(_first, "Change", quantity: 1m)];
        QuoteItem[] after = [Item(second, "keep "), Item(second, "New", price: 7m), Item(second, "Change", quantity: 3m, discount: 10m)];

        var diff = QuoteRevisionDiffer.Compare(_first, before, second, after, showCost: true);

        var added = Assert.Single(diff.Items.Added);
        var removed = Assert.Single(diff.Items.Removed);
        var modified = Assert.Single(diff.Items.Modified);
        Assert.Equal("New", added.Description);
        Assert.Equal("Gone", removed.Description);
        Assert.Equal("Change", modified.Description);
        Assert.Equal(["quantity", "discount_percentage", "line_total"], modified.Changes.Keys);
        Assert.Equal(1m, modified.Changes["quantity"].From);
        Assert.Equal(3m, modified.Changes["quantity"].To);
        Assert.Equal(("QT-1", "QT-2", 2), (diff.From.QuoteNumber, diff.To.QuoteNumber, diff.To.RevisionNumber));
    }

    [Fact]
    public void Compare_MatchesLinesThatRepeatInOrderAndByProduct()
    {
        var second = Revision();
        var product = Guid.NewGuid();
        QuoteItem[] before = [Item(_first, "Twin"), Item(_first, "Twin", price: 50m), ForProduct(Item(_first, "Twin"), product)];
        QuoteItem[] after = [Item(second, "Twin"), Item(second, "Twin", price: 60m), ForProduct(Item(second, "Twin"), product)];

        var diff = QuoteRevisionDiffer.Compare(_first, before, second, after, showCost: true);

        var modified = Assert.Single(diff.Items.Modified);
        Assert.Equal(50m, modified.Changes["unit_price"].From);
        Assert.Equal(60m, modified.Changes["unit_price"].To);
        Assert.Empty(diff.Items.Added);
        Assert.Empty(diff.Items.Removed);
    }

    [Fact]
    public void Compare_DetectsOptionalSelectionTaxAndCostChanges()
    {
        var second = Revision();
        var oldLine = Item(_first, "Opt", cost: 10m);
        var newLine = Item(second, "Opt", cost: 12m);
        newLine.SetOptional(isOptional: true, isSelected: false);

        var shown = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [newLine], showCost: true);
        var hidden = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [newLine], showCost: false);

        var changes = Assert.Single(shown.Items.Modified).Changes;
        Assert.Equal(["cost_price", "is_optional", "is_selected"], changes.Keys);
        Assert.Equal((false, true), (changes["is_optional"].From, changes["is_optional"].To));
        Assert.DoesNotContain("cost_price", Assert.Single(hidden.Items.Modified).Changes.Keys);
    }

    [Fact]
    public void Compare_ComparesTheConfigurationSelectionIgnoringKeyOrderAndHidingCostsFromOtherRoles()
    {
        var second = Revision();
        var oldLine = Item(_first, "Cfg", snapshot: /*lang=json,strict*/ "{\"selection\":{\"b\":2,\"a\":1}}");
        var sameLine = Item(second, "Cfg", snapshot: /*lang=json,strict*/ "{\"selection\":{\"a\":1,\"b\":2}}");
        var changedLine = Item(second, "Cfg", snapshot: /*lang=json,strict*/ "{\"selection\":{\"a\":9,\"b\":2}}");
        var costOld = Item(_first, "Cost", snapshot: /*lang=json,strict*/ "{\"cost\":5,\"color\":\"red\"}");
        var costNew = Item(second, "Cost", snapshot: /*lang=json,strict*/ "{\"cost\":9,\"color\":\"red\"}");
        var arrayLine = Item(second, "Arr", snapshot: "[1,2]");
        var arrayOld = Item(_first, "Arr", snapshot: null);

        var same = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [sameLine], showCost: true);
        var changed = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [changedLine], showCost: true);
        var costShown = QuoteRevisionDiffer.Compare(_first, [costOld], second, [costNew], showCost: true);
        var costHidden = QuoteRevisionDiffer.Compare(_first, [costOld], second, [costNew], showCost: false);
        var arrays = QuoteRevisionDiffer.Compare(_first, [arrayOld], second, [arrayLine], showCost: true);

        Assert.Empty(same.Items.Modified);
        Assert.True(Assert.Single(changed.Items.Modified).Changes.ContainsKey("configuration"));
        Assert.True(Assert.Single(costShown.Items.Modified).Changes.ContainsKey("configuration"));
        Assert.Empty(costHidden.Items.Modified);
        Assert.Empty(arrays.Items.Modified);
    }

    [Fact]
    public void Compare_ReportsTheTotalsAndLeavesCostsAndMarginOutForOtherRoles()
    {
        var second = Revision();
        _first.SetTotals(100m, 0m, 100m, 22m, 122m);
        second.SetTotals(200m, 0m, 200m, 44m, 244m);
        var oldLine = Item(_first, "A", cost: 40m);
        var newLine = Item(second, "A", price: 200m, cost: 40m);

        var shown = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [newLine], showCost: true);
        var hidden = QuoteRevisionDiffer.Compare(_first, [oldLine], second, [newLine], showCost: false);

        Assert.Equal(new QuoteDiffTotal(100m, 200m, 100m), shown.Totals["total_net"]);
        Assert.Equal(new QuoteDiffTotal(122m, 244m, 122m), shown.Totals["total_gross"]);
        Assert.Equal(new QuoteDiffTotal(40m, 40m, 0m), shown.Totals["cost_total"]);
        Assert.Equal(new QuoteDiffTotal(60m, 160m, 100m), shown.Totals["margin_amount"]);
        Assert.Equal(new QuoteDiffTotal(60m, 80m, 20m), shown.Totals["margin_percent"]);
        Assert.Equal(["total_net", "total_tax", "total_gross"], hidden.Totals.Keys);
    }

    [Fact]
    public void Compare_AMarginPercentThatIsUndefinedHasNoDelta()
    {
        var second = Revision();

        var diff = QuoteRevisionDiffer.Compare(_first, [], second, [], showCost: true);

        Assert.Equal(new QuoteDiffTotal(null, null, null), diff.Totals["margin_percent"]);
    }

    [Fact]
    public void Compare_RefusesQuotesOfDifferentGroupsAndNullArguments()
    {
        var other = SalesFixtures.Quote("QT-9");

        var refused = Assert.Throws<RequestValidationException>(() => QuoteRevisionDiffer.Compare(_first, [], other, [], showCost: true));
        Assert.True(refused.Errors.ContainsKey("quote"));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Compare(null!, [], other, [], showCost: true));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Compare(_first, null!, other, [], showCost: true));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Compare(_first, [], null!, [], showCost: true));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Compare(_first, [], other, null!, showCost: true));
    }

    private static QuoteItem Item(Quote quote, string description, decimal quantity = 1m, decimal price = 100m, decimal discount = 0m, decimal cost = 0m, string? snapshot = null)
    {
        var item = new QuoteItem(quote.Id, description, quantity, price, 22m);
        item.SetAmounts(discount, quantity * price * (100m - discount) / 100m);
        item.SetCosts(cost, 0m);
        item.SetConfigurationSnapshot(snapshot);
        return item;
    }

    private static QuoteItem ForProduct(QuoteItem item, Guid product)
    {
        item.SetProduct(product);
        return item;
    }

    private Quote Revision() => _first.CreateRevision("QT-2", SalesFixtures.Today);
}
