// <copyright file="DropshipmentPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentPresenterTests
{
    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Map_CopiesTheRecipientAndTheStatus()
    {
        var dropship = New();

        var dto = DropshipmentPresenter.Map(dropship);

        Assert.Equal((dropship.Id, dropship.PurchaseOrderId, dropship.SalesOrderId, "pending"), (dto.Id, dto.PurchaseOrderId, dto.SalesOrderId, dto.Status));
        Assert.Equal(("Final Customer", "Via Roma", "1", "6900", "Lugano", "TI", "CH", "+41 91", "a@b.ch", "Back door"), (dto.RecipientName, dto.RecipientStreet, dto.RecipientHouseNumber, dto.RecipientPostalCode, dto.RecipientCity, dto.RecipientRegion, dto.RecipientCountryCode, dto.RecipientPhone, dto.RecipientEmail, dto.DeliveryNotes));
    }

    [Fact]
    public void Map_WithoutAnythingIssuedHasNoDocumentAndNoMovements()
    {
        var dto = DropshipmentPresenter.Map(New());

        Assert.Equal((null, null, false, null, null, "auto"), (dto.DdtNumber, dto.DdtPayload, dto.BillingAuthorized, dto.BillingAuthorizationReference, dto.VatScheme, dto.VatSchemeSource));
        Assert.Empty(dto.VatAnnotationKeys);
        Assert.Null(dto.VirtualStockMovements);
    }

    [Fact]
    public void Map_ParsesTheDocumentAndTheAnnotationKeys()
    {
        var dropship = New();
        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "IT", "DE", "DE"), DropshipVatSchemes.SourceAuto);
        dropship.IssueDdt("DRO-1", Moment, /*lang=json,strict*/ "{\"number\":\"DRO-1\"}");
        dropship.RecordDelivery(true, Moment, "POD", "SHIP", Moment, "DSB-1");

        var dto = DropshipmentPresenter.Map(dropship);

        Assert.Equal(("DRO-1", Moment), (dto.DdtNumber, dto.DdtIssuedAt));
        Assert.Equal("DRO-1", dto.DdtPayload!.Value.GetProperty("number").GetString());
        Assert.Equal(2, dto.VatAnnotationKeys.Count);
        Assert.Equal((DropshipVatSchemes.NationalTriangulation, true, true, true, "dispatches"), (dto.VatScheme, dto.VatReverseChargeSale, dto.VatZeroRatedSale, dto.IntrastatRequired, dto.IntrastatFlow));
        Assert.Equal((true, Moment, "DSB-1", Moment, "POD", "SHIP"), (dto.BillingAuthorized, dto.BillingAuthorizedAt, dto.BillingAuthorizationReference, dto.DeliveredAt, dto.DeliveryProofReference, dto.SupplierShipmentReference));
    }

    [Fact]
    public void Map_BlankJsonColumnsAreEmpty()
    {
        var dropship = New();
        dropship.IssueDdt("DRO-1", Moment, " ");

        var dto = DropshipmentPresenter.Map(dropship);

        Assert.Null(dto.DdtPayload);
        Assert.Empty(dto.VatAnnotationKeys);
    }

    [Fact]
    public void Map_WithMovementsListsThem()
    {
        var dropship = New();
        var line = Guid.NewGuid();
        var movement = new PurchaseOrderVirtualStockMovement(dropship.Id, line, PurchaseOrderVirtualStockMovement.In, Moment);
        movement.Value(10m, "PCE", 5m, 50m);

        var dto = DropshipmentPresenter.Map(dropship, [movement]);

        var row = Assert.Single(dto.VirtualStockMovements!);
        Assert.Equal((line, "in", "10.0000", "PCE", "5.000000", "50.00", Moment), (row.PurchaseOrderLineId, row.Direction, row.QuantityBase, row.BaseUom, row.UnitCostBase, row.ValuedAmount, row.MovedAt));
    }

    [Fact]
    public void Map_SerializesTheVatAnnotationsAsAnArray()
    {
        var dropship = New();
        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "DE", "IT", "IT"), DropshipVatSchemes.SourceAuto);

        var json = JsonSerializer.Serialize(DropshipmentPresenter.Map(dropship));

        Assert.Contains("\"VatAnnotationKeys\":[\"procurement.dropship.vat.annotation.reverse_charge_art_46_dl_331_93\"]", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Map_RefusesAMissingDropshipment() =>
        Assert.Throws<ArgumentNullException>(() => DropshipmentPresenter.Map(null!));

    [Fact]
    public void MapMovement_RefusesAMissingMovement() =>
        Assert.Throws<ArgumentNullException>(() => DropshipmentPresenter.MapMovement(null!));

    private static PurchaseOrderDropship New()
    {
        var dropship = new PurchaseOrderDropship(Guid.NewGuid(), Guid.NewGuid(), "Final Customer", "Via Roma", "6900", "Lugano", "CH");
        dropship.DescribeRecipient("1", "TI", "+41 91", "a@b.ch", "Back door");
        return dropship;
    }
}
