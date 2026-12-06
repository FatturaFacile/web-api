// <copyright file="PurchaseOrderConfirmationLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderConfirmationLineTests
{
    [Fact]
    public void Constructor_KeepsTheOrderedAndTheConfirmedFigures()
    {
        var confirmation = Guid.NewGuid();
        var line = Guid.NewGuid();

        var row = new PurchaseOrderConfirmationLine(confirmation, line, 10m, 8m, 5m, 6m);

        Assert.Equal((confirmation, line, 10m, 8m, 5m, 6m), (row.PurchaseOrderConfirmationId, row.PurchaseOrderLineId, row.OrderedQuantity, row.ConfirmedQuantity, row.OrderedUnitPrice, row.ConfirmedUnitPrice));
        Assert.Equal(0, row.DeliveryDelayDays);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var row = new PurchaseOrderConfirmationLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 1m, 1m);
        var tenant = Guid.NewGuid();

        row.AssignTenant(tenant);

        Assert.Equal(tenant, row.TenantId);
    }

    [Fact]
    public void ApplyVariance_StoresEveryVariance()
    {
        var row = new PurchaseOrderConfirmationLine(Guid.NewGuid(), Guid.NewGuid(), 10m, 8m, 5m, 6m);
        var requested = new DateOnly(2026, 12, 10);
        var confirmed = new DateOnly(2026, 12, 15);

        row.ApplyVariance(new ConfirmationLineVariance(requested, confirmed, -2m, -2m, 1m, 20m, 8m, 5, " Short of stock "));

        Assert.Equal((requested, confirmed, -2m, -2m, 1m, 20m, 8m, 5, "Short of stock"), (row.RequestedDeliveryDate, row.ConfirmedDeliveryDate, row.QuantityVariance, row.QuantityVarianceBase, row.PriceVariance, row.PriceVariancePercent, row.LineTotalVariance, row.DeliveryDelayDays, row.VarianceReason));
    }

    [Fact]
    public void ApplyVariance_RefusesNullAndATooLongReason()
    {
        var row = new PurchaseOrderConfirmationLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 1m, 1m);

        _ = Assert.Throws<ArgumentNullException>(() => row.ApplyVariance(null!));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => row.ApplyVariance(new ConfirmationLineVariance(null, null, 0m, 0m, 0m, 0m, 0m, 0, new string('x', PurchaseOrderConfirmationLine.ReasonMaxLength + 1))));
    }
}
