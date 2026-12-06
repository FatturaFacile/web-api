// <copyright file="PassiveInvoiceWithholdingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PassiveInvoiceWithholdingTests
{
    [Fact]
    public void New_StoresTheMandatoryFields()
    {
        var invoice = Guid.NewGuid();
        var supplier = Guid.NewGuid();

        var withholding = new PassiveInvoiceWithholding(invoice, supplier, " RT02 ", 20m, 200m);

        Assert.Equal((invoice, supplier, "RT02", 20m, 200m), (withholding.PassiveInvoiceId, withholding.SupplierId, withholding.Type, withholding.Rate, withholding.Amount));
        Assert.Null(withholding.Reason);
        Assert.Null(withholding.TaxableAmount);
        Assert.Null(withholding.WithheldYear);
        Assert.Null(withholding.TenantId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void New_DefaultsTheTypeToRt01(string? type) =>
        Assert.Equal(PassiveInvoiceWithholding.DefaultType, new PassiveInvoiceWithholding(Guid.NewGuid(), Guid.NewGuid(), type!, 0m, 0m).Type);

    [Fact]
    public void SetDetails_KeepsTheFirstTwoLettersOfTheReason()
    {
        var withholding = new PassiveInvoiceWithholding(Guid.NewGuid(), Guid.NewGuid(), "RT01", 0m, 0m);
        var tenant = Guid.NewGuid();

        withholding.SetDetails(" A-reason ", 1000m, 2026);
        withholding.AssignTenant(tenant);

        Assert.Equal(("A-", 1000m, 2026, tenant), (withholding.Reason, withholding.TaxableAmount, withholding.WithheldYear, withholding.TenantId));
        withholding.SetDetails("B", null, null);
        Assert.Equal("B", withholding.Reason);
        withholding.SetDetails(" ", null, null);
        Assert.Null(withholding.Reason);
    }
}
