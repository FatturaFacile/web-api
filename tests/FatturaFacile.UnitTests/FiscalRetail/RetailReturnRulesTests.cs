// <copyright file="RetailReturnRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.UnitTests.FiscalRetail;

/// <summary>Amounts, names and validation of the returns, invoices and drawer movements of fiscal retail.</summary>
public sealed class RetailReturnRulesTests
{
    /// <summary>The parts of a line add up to the cent.</summary>
    [Fact]
    public void Parts_AddUpToTheLine()
    {
        var sold = new PosOrderLine { Quantity = 3, NetAmount = 10m, VatAmount = 1m, VatRate = 10m };

        var first = RetailReturnAmounts.Of(sold, 1, []);
        var second = RetailReturnAmounts.Of(sold, 1, [first]);
        var last = RetailReturnAmounts.Of(sold, 1, [first, second]);

        Assert.Equal(10m, first.NetAmount + second.NetAmount + last.NetAmount);
        Assert.Equal(1m, first.TaxAmount + second.TaxAmount + last.TaxAmount);
        Assert.Equal(last.NetAmount + last.TaxAmount, last.GrossAmount);
    }

    /// <summary>Drawer kinds translate both ways; refunds keep their name.</summary>
    /// <param name="retail">The retail kind.</param>
    /// <param name="till">The till kind.</param>
    [Theory]
    [InlineData("pay_in", "cash_in")]
    [InlineData("pay_out", "cash_out")]
    [InlineData("safe_drop", "safe_drop")]
    public void DrawerKinds_Translate(string retail, string till)
    {
        Assert.Equal(till, RetailCashMovementTypes.ToTill(retail));
        Assert.Equal(retail, RetailCashMovementTypes.FromTill(till));
        Assert.Equal(PosCashMovementTypes.CashRefund, RetailCashMovementTypes.FromTill(PosCashMovementTypes.CashRefund));
    }

    /// <summary>The requests are checked before anything is read.</summary>
    [Fact]
    public void Requests_AreValidated()
    {
        var line = new RetailReturnLineInput(Guid.NewGuid(), 1);
        var returns = new CreateRetailReturnCommandValidator();
        var movements = new RecordRetailCashMovementCommandValidator();

        Assert.True(returns.Validate(new CreateRetailReturnCommand(Guid.NewGuid(), [line], RetailRefundMethods.Cash, Reason: null)).IsValid);
        Assert.False(returns.Validate(new CreateRetailReturnCommand(Guid.NewGuid(), [line, line], RetailRefundMethods.Cash, Reason: null)).IsValid);
        Assert.False(returns.Validate(new CreateRetailReturnCommand(Guid.NewGuid(), [line], "voucher", Reason: null)).IsValid);
        Assert.False(returns.Validate(new CreateRetailReturnCommand(Guid.NewGuid(), [line], RetailRefundMethods.Cash, Reason: null, JsonElement.Parse("{}"))).IsValid);
        Assert.False(new RefundRetailSaleCommandValidator().Validate(new RefundRetailSaleCommand(PosSessionId: null, "cash", Reason: null)).IsValid);
        Assert.False(new InvoiceRetailSaleCommandValidator().Validate(new InvoiceRetailSaleCommand(Guid.NewGuid(), Simplified: true)).IsValid);
        Assert.False(movements.Validate(new RecordRetailCashMovementCommand("pay_out", 1, Reason: null)).IsValid);
        Assert.True(movements.Validate(new RecordRetailCashMovementCommand("pay_in", 1, Reason: null)).IsValid);
        Assert.False(new ListRetailZReportsQueryValidator().Validate(new ListRetailZReportsQuery(new(), "soon", To: null)).IsValid);
    }
}
