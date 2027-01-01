// <copyright file="OwnRfqValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Input rules of the bids a signed-in supplier sends.</summary>
public sealed class OwnRfqValidatorTests
{
    /// <summary>The bid keeps the field names of the invitation link.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bid_ReportsTheFieldsOfTheBid()
    {
        var bid = new SubmitRfqBidCommand(Token: null) { Lines = [new RfqBidLineInput { RfqLineId = Guid.NewGuid(), UnitPrice = -1m, MinimumOrderQuantity = -1m }] };
        var result = await new SubmitOwnRfqBidCommandValidator().ValidateAsync(new SubmitOwnRfqBidCommand("t", Guid.NewGuid(), bid, Client: null));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "lines.0.unit_price", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "lines.0.minimum_order_quantity", StringComparison.Ordinal));
    }

    /// <summary>A simple quote needs priced lines.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Quote_NeedsPricedLines()
    {
        var validator = new SubmitOwnRfqQuoteCommandValidator();
        var empty = await validator.ValidateAsync(Quote([]));
        var unpriced = await validator.ValidateAsync(Quote([new(Guid.NewGuid(), UnitPrice: null, Quantity: null, TaxRate: null, LeadTimeDays: null)]));
        var valid = await validator.ValidateAsync(Quote([new(Guid.NewGuid(), 10m, Quantity: null, TaxRate: null, LeadTimeDays: 5)]));

        Assert.False(empty.IsValid);
        Assert.False(unpriced.IsValid);
        Assert.True(valid.IsValid);
    }

    private static SubmitOwnRfqQuoteCommand Quote(IReadOnlyList<PortalQuoteLineInput> lines) =>
        new("t", Guid.NewGuid(), new PortalQuoteInput("Q-1", ValidUntil: null, LeadTimeDays: null, Notes: null, lines), Client: null);
}
