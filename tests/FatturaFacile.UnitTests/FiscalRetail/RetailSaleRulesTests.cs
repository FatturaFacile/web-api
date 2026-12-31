// <copyright file="RetailSaleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.UnitTests.FiscalRetail;

/// <summary>Refund limits and validation of tickets, offline batches and tills.</summary>
public sealed class RetailSaleRulesTests
{
    /// <summary>A refund is limited to what was paid that way, net of earlier returns.</summary>
    [Fact]
    public void Refunds_FollowThePayments()
    {
        var card = new RetailSalePaid(Cash: 0m, Electronic: 40m, Account: 0m, Loyalty: 0m);
        var account = new RetailSalePaid(0m, 0m, 40m, 0m);
        var earlier = new[] { new RetailReturn { RefundMethod = RetailRefundMethods.Card, OtherRefunded = 30m } };

        Assert.False(RetailRefundLimits.Covers(RetailRefundMethods.Cash, 1m, card, []));
        Assert.True(RetailRefundLimits.Covers(RetailRefundMethods.Card, 40m, card, []));
        Assert.True(RetailRefundLimits.Covers(RetailRefundMethods.Card, 10m, card, earlier));
        Assert.False(RetailRefundLimits.Covers(RetailRefundMethods.Card, 11m, card, earlier));
        Assert.False(RetailRefundLimits.Covers(RetailRefundMethods.StoreCredit, 11m, card, earlier));
        Assert.False(RetailRefundLimits.Covers(RetailRefundMethods.StoreCredit, 10m, account, []));
        Assert.True(RetailRefundLimits.Covers(RetailRefundMethods.Other, 40m, account, []));
        Assert.True(RetailRefundLimits.Covers(RetailRefundMethods.Cash, 0m, account, []));
    }

    /// <summary>A batch needs distinct client keys; a ticket line needs a product and a prepaid payment its code.</summary>
    [Fact]
    public void Sales_AreValidated()
    {
        var line = new RetailTicketItemInput(Guid.NewGuid(), Description: null, 1m, UnitPrice: null, TaxRate: null);
        var sale = new RetailSaleInput { ClientUuid = Guid.NewGuid(), PosSessionId = Guid.NewGuid(), Items = [line] };
        var batch = new SyncRetailSalesCommandValidator();

        Assert.True(batch.Validate(new SyncRetailSalesCommand(PosTerminalId: null, [sale])).IsValid);
        Assert.False(batch.Validate(new SyncRetailSalesCommand(PosTerminalId: null, [sale, sale])).IsValid);
        Assert.False(batch.Validate(new SyncRetailSalesCommand(PosTerminalId: null, [sale with { ClientUuid = null }])).IsValid);
        var rules = new RetailSaleInputValidator();
        Assert.False(rules.Validate(sale with { Items = [line with { ProductId = null, Description = "Free", UnitPrice = 1m, TaxRate = 0m }] }).IsValid);
        Assert.False(rules.Validate(sale with { Payments = [new RetailTicketPaymentInput(RetailPaymentMethods.GiftCard, 5m)] }).IsValid);
        Assert.False(rules.Validate(sale with { Payments = [new RetailTicketPaymentInput("barter", 5m)] }).IsValid);
    }

    /// <summary>A new till needs a code and a name; a conflict is settled by discarding or reassigning it.</summary>
    [Fact]
    public void TillsAndConflicts_AreValidated()
    {
        var till = new SaveRetailTerminalCommandValidator();
        var resolve = new ResolveRetailSyncConflictCommandValidator();

        Assert.False(till.Validate(new SaveRetailTerminalCommand()).IsValid);
        Assert.True(till.Validate(new SaveRetailTerminalCommand { Id = Guid.NewGuid() }).IsValid);
        Assert.False(till.Validate(new SaveRetailTerminalCommand { Id = Guid.NewGuid(), PaymentMethods = ["barter"] }).IsValid);
        Assert.True(resolve.Validate(new ResolveRetailSyncConflictCommand("discard", PosSessionId: null, Note: null)).IsValid);
        Assert.False(resolve.Validate(new ResolveRetailSyncConflictCommand("reassign", PosSessionId: null, Note: null)).IsValid);
        Assert.Equal(["cash", "card"], RetailTerminalMethods.Split("cash,card"));
        Assert.Empty(RetailTerminalMethods.Split(stored: null));
    }
}
