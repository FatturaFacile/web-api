// <copyright file="PosSaleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.UnitTests.PointOfSale;

/// <summary>The money, stock and sealing rules of a till sale.</summary>
public sealed class PosSaleRulesTests
{
    /// <summary>Line amounts round half away from zero and group by rate.</summary>
    [Fact]
    public void Totals_RoundAndGroupByRate()
    {
        var amounts = PosTotals.Line(quantity: 3m, unitPriceNet: 0.335m, discountPercent: 0m, vatRate: 8.1m);
        var rows = PosTotals.ByRate(
        [
            new PosOrderLine { VatRate = 8.1m, NetAmount = 10m, VatAmount = 0.81m, LineTotalGross = 10.81m },
            new PosOrderLine { VatRate = 8.1m, NetAmount = 5m, VatAmount = 0.41m, LineTotalGross = 5.41m },
            new PosOrderLine { VatRate = 2.6m, NetAmount = 1m, VatAmount = 0.03m, LineTotalGross = 1.03m },
        ]);

        Assert.Equal(1.01m, amounts.Net);
        Assert.Equal(0.08m, amounts.Vat);
        Assert.Equal(1.09m, amounts.Gross);
        Assert.Equal(2, rows.Count);
        Assert.Equal(15m, rows.Single(r => r.Rate == 8.1m).Net);
    }

    /// <summary>Cash is rounded to five centimes and gives change; other tenders never exceed the total.</summary>
    [Fact]
    public void Settlement_RoundsCash_GivesChange_AndRefusesWrongPayments()
    {
        var settled = PosTenderSettlement.Settle(21.62m, roundCash: true, [new PosPaymentInput(PosTenderTypes.Cash, 50m)]);
        var shortfall = Assert.Throws<BusinessRuleViolationException>(() => PosTenderSettlement.Settle(10m, roundCash: false, [new PosPaymentInput(PosTenderTypes.Cash, 9m)]));
        var excess = Assert.Throws<BusinessRuleViolationException>(() => PosTenderSettlement.Settle(10m, roundCash: false, [new PosPaymentInput(PosTenderTypes.CardEft, 11m)]));

        Assert.Equal(-0.02m, settled.CashRounding);
        Assert.Equal(28.40m, settled.ChangeGiven);
        Assert.Equal(21.60m, Assert.Single(settled.Tenders).Amount);
        Assert.Equal("pos_payment_short", shortfall.Code);
        Assert.Equal("pos_payment_excess", excess.Code);
    }

    /// <summary>Stock is taken from the picked lot first and never beyond what is available.</summary>
    [Fact]
    public void Demand_TakesThePickedLotFirst_UpToTheStock()
    {
        var lot = Guid.NewGuid();
        var loose = Quant(null, 2m);
        var picked = Quant(lot, 3m);
        var demand = new PosStockDemand([loose, picked]);

        var first = demand.Take(2m, lot);
        var second = demand.Take(5m);

        Assert.Equal(2m, first);
        Assert.Equal(3m, second);
        Assert.Equal(3m, demand.Planned.Single(p => p.Quant == picked).Quantity);
        Assert.Equal(2m, demand.Planned.Single(p => p.Quant == loose).Quantity);
    }

    /// <summary>The expected drawer counts the float, the cash sales and the movements.</summary>
    [Fact]
    public void Figures_ComputeTheDrawer()
    {
        var session = new PosSession { OpeningFloat = 100m };
        var data = new PosShiftData(
            [new PosOrder { Status = PosOrderStatuses.Paid, TotalGross = 20m }],
            [],
            [new PosPaymentLine { TenderType = PosTenderTypes.Cash, Amount = 20m }],
            [new PosCashMovement { Type = PosCashMovementTypes.SafeDrop, Amount = 50m }],
            ParkedCount: 1);

        var figures = PosFigures.Compute(session, data);

        Assert.Equal(70m, figures.Cash.ExpectedClosingCash);
        Assert.Equal(1, figures.ParkedOrdersCount);
        Assert.Equal(20m, figures.GrossTotal);
    }

    /// <summary>The seal of a report depends on its content, number and predecessor.</summary>
    [Fact]
    public void Hash_ChainsTheReports()
    {
        var first = PosZReportRows.Hash(null, "Z-T1-000001", "{}");

        Assert.Equal(64, first.Length);
        Assert.Equal(first, PosZReportRows.Hash(null, "Z-T1-000001", "{}"));
        Assert.NotEqual(first, PosZReportRows.Hash(first, "Z-T1-000001", "{}"));
        Assert.NotEqual(first, PosZReportRows.Hash(null, "Z-T1-000001", "{ }"));
    }

    /// <summary>Carts and documents are validated before anything is priced.</summary>
    [Fact]
    public void Validators_RefuseIncompleteInput()
    {
        var order = new PosOrderInputValidator().Validate(new PosOrderInput());
        var sync = new SyncPosOrdersCommandValidator().Validate(new SyncPosOrdersCommand([new PosOrderInput()], [new PosSyncMovementInput(null, null, null, null)]));
        var close = new ClosePosSessionCommandValidator().Validate(new ClosePosSessionCommand(null, [new PosDenominationInput(-1m, 1)], null));

        Assert.False(order.IsValid);
        Assert.False(sync.IsValid);
        Assert.Equal(2, close.Errors.Count);
    }

    private static StockQuant Quant(Guid? lotId, decimal quantity)
    {
        var quant = new StockQuant(Guid.NewGuid(), Guid.NewGuid(), lotId);
        typeof(BaseEnterpriseEntity).GetProperty(nameof(BaseEnterpriseEntity.Id))!.SetValue(quant, Guid.NewGuid());
        quant.Add(quantity);
        return quant;
    }
}
