// <copyright file="CommercialDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class CommercialDocumentTests
{
    [Fact]
    public void New_StoresTheFiscalIdentityAndStartsPending()
    {
        var document = new CommercialDocument(" sale ", 2026, 7, " RT-2026-7 ", new DateOnly(2026, 3, 1));

        Assert.Equal((CommercialDocument.SaleType, 2026, 7, "RT-2026-7", new DateOnly(2026, 3, 1)), (document.DocumentType, document.FiscalYear, document.SequentialNumber, document.DocumentNumber, document.IssueDate));
        Assert.Equal(CommercialDocument.PendingGatewayStatus, document.GatewayStatus);
        Assert.Equal((0m, 0m, 0m), (document.TotalNet, document.TotalTax, document.TotalGross));
        Assert.Null(document.TenantId);
    }

    [Fact]
    public void New_RequiresATypeAndANumber()
    {
        Assert.Throws<ArgumentException>(() => new CommercialDocument(" ", 2026, 1, "N", new DateOnly(2026, 3, 1)));
        Assert.Throws<ArgumentException>(() => new CommercialDocument("sale", 2026, 1, string.Empty, new DateOnly(2026, 3, 1)));
    }

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var document = new CommercialDocument("sale", 2026, 1, "N", new DateOnly(2026, 3, 1));
        var tenant = Guid.NewGuid();

        document.SetTotals(100m, 22m, 122m);
        document.AssignTenant(tenant);

        Assert.Equal((100m, 22m, 122m, tenant), (document.TotalNet, document.TotalTax, document.TotalGross, document.TenantId));
    }
}
