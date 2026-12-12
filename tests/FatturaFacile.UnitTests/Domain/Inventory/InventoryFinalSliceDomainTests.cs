// <copyright file="InventoryFinalSliceDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class InventoryFinalSliceDomainTests
{
    [Fact]
    public void StockLot_AttachCoa_StoresTheFile()
    {
        var lot = new StockLot(Guid.CreateVersion7(), "L1");
        Assert.False(lot.HasCoa);

        lot.AttachCoa("lot-coa/t/l", "coa.pdf", "application/pdf", 18);

        Assert.True(lot.HasCoa);
        Assert.Equal("coa.pdf", lot.CoaOriginalName);
        Assert.Equal("application/pdf", lot.CoaMimeType);
        Assert.Equal(18, lot.CoaSize);
        Assert.Equal("lot-coa/t/l", lot.CoaDocumentPath);
    }

    [Theory]
    [InlineData("", "n", "m")]
    [InlineData("p", " ", "m")]
    [InlineData("p", "n", "")]
    public void StockLot_AttachCoa_RejectsBlankValues(string path, string name, string mime)
    {
        var lot = new StockLot(Guid.CreateVersion7(), "L1");

        Assert.ThrowsAny<ArgumentException>(() => lot.AttachCoa(path, name, mime, 1));
    }

    [Fact]
    public void WarehouseZone_Rename_ChangesTheNameAndRejectsBlank()
    {
        var zone = new WarehouseZone(Guid.CreateVersion7(), "Z", "Old");

        zone.Rename("New");

        Assert.Equal("New", zone.Name);
        Assert.ThrowsAny<ArgumentException>(() => zone.Rename(" "));
    }

    [Fact]
    public void SafetyDataSheetDelivery_Record_KeepsSentAtOnlyWhenSent()
    {
        var delivery = new SafetyDataSheetDelivery(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7());
        var at = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        Assert.Equal(SafetyDataSheetDelivery.Failed, delivery.Status);

        delivery.Record("a@b.test", SafetyDataSheetDelivery.Sent, null, at);
        Assert.Equal(at, delivery.SentAt);

        delivery.Record("a@b.test", SafetyDataSheetDelivery.Failed, new string('x', 2000), at);
        Assert.Null(delivery.SentAt);
        Assert.Equal(SafetyDataSheetDelivery.ErrorMaxLength, delivery.Error!.Length);

        Assert.ThrowsAny<ArgumentException>(() => delivery.Record(null, " ", null, at));
        delivery.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, delivery.TenantId);
    }
}
