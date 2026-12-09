// <copyright file="PurchaseOrderDropshipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderDropshipTests
{
    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsPendingAndNormalizesTheRecipient()
    {
        var order = Guid.NewGuid();
        var sales = Guid.NewGuid();

        var dropship = new PurchaseOrderDropship(order, sales, " Final Customer ", "Via Roma", "6900", "Lugano", "ch");

        Assert.Equal((order, sales, DropshipStatuses.Pending, "Final Customer", "CH"), (dropship.PurchaseOrderId, dropship.SalesOrderId, dropship.Status, dropship.RecipientName, dropship.RecipientCountryCode));
        Assert.Equal((false, DropshipVatSchemes.SourceAuto, null), (dropship.BillingAuthorized, dropship.VatSchemeSource, dropship.DdtNumber));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_RefusesAnEmptyRecipientName(string name) =>
        Assert.ThrowsAny<ArgumentException>(() => new PurchaseOrderDropship(Guid.NewGuid(), null, name, "Via Roma", "6900", "Lugano", "CH"));

    [Fact]
    public void Entity_IsAssignedToTheTenantAndTheCompany()
    {
        var dropship = New();
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        dropship.AssignTenant(tenant);
        dropship.AssignCompany(company);

        Assert.Equal((tenant, company), (dropship.TenantId, dropship.CompanyId));
    }

    [Fact]
    public void DescribeRecipient_StoresTheOptionalPartsOfTheAddress()
    {
        var dropship = New();

        dropship.DescribeRecipient(" 12 ", "TI", "+41 91", "a@b.ch", "Back door");

        Assert.Equal(("12", "TI", "+41 91", "a@b.ch", "Back door"), (dropship.RecipientHouseNumber, dropship.RecipientRegion, dropship.RecipientPhone, dropship.RecipientEmail, dropship.DeliveryNotes));
    }

    [Fact]
    public void DescribeRecipient_EmptyPartsAreCleared()
    {
        var dropship = New();
        dropship.DescribeRecipient("1", "TI", "1", "a@b.ch", "x");

        dropship.DescribeRecipient(null, " ", null, null, null);

        Assert.Equal((null, null, null, null, null), (dropship.RecipientHouseNumber, dropship.RecipientRegion, dropship.RecipientPhone, dropship.RecipientEmail, dropship.DeliveryNotes));
    }

    [Fact]
    public void ApplyVat_AutomaticallyStoresTheResolutionAndDiscardsAnOverride()
    {
        var dropship = New();
        const string reason = "Agreed with the auditor";
        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "DE", "IT", "IT"), DropshipVatSchemes.SourceManual);
        dropship.RecordVatOverride(reason, Guid.NewGuid(), Moment);

        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "IT", "DE", "DE"), DropshipVatSchemes.SourceAuto);

        Assert.Equal((DropshipVatSchemes.NationalTriangulation, DropshipVatSchemes.SourceAuto, "IT", "IT", "DE"), (dropship.VatScheme, dropship.VatSchemeSource, dropship.VatBuyerCountry, dropship.VatSupplierCountry, dropship.VatCustomerCountry));
        Assert.Equal((false, true, false, true, false), (dropship.VatReverseChargePurchase, dropship.VatReverseChargeSale, dropship.VatImport, dropship.VatZeroRatedSale, dropship.VatRequiresForeignRegistration));
        Assert.Equal((true, "dispatches", "art. 58 c.1 DL 331/93"), (dropship.IntrastatRequired, dropship.IntrastatFlow, dropship.VatLegalReference));
        Assert.Equal(2, JsonSerializer.Deserialize<List<string>>(dropship.VatAnnotationKeys!)!.Count);
        Assert.Equal((null, null, null), (dropship.VatOverrideReason, dropship.VatOverriddenBy, dropship.VatOverriddenAt));
    }

    [Fact]
    public void ApplyVat_ManuallyKeepsTheOverrideDetails()
    {
        var dropship = New();
        var user = Guid.NewGuid();

        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "DE", "IT", "IT"), DropshipVatSchemes.SourceManual);
        dropship.RecordVatOverride(" Agreed with the auditor ", user, Moment);

        Assert.Equal((DropshipVatSchemes.IntraEuAcquisition, DropshipVatSchemes.SourceManual, "Agreed with the auditor", user, Moment), (dropship.VatScheme, dropship.VatSchemeSource, dropship.VatOverrideReason, dropship.VatOverriddenBy, dropship.VatOverriddenAt));
    }

    [Fact]
    public void ApplyVat_RefusesAMissingResolution() =>
        Assert.Throws<ArgumentNullException>(() => New().ApplyVat(null!, DropshipVatSchemes.SourceAuto));

    [Fact]
    public void RecordVatOverride_RefusesAnEmptyReason() =>
        Assert.ThrowsAny<ArgumentException>(() => New().RecordVatOverride(" ", null, Moment));

    [Fact]
    public void IssueDdt_MovesAPendingDropshipmentToDdtIssued()
    {
        var dropship = New();

        dropship.IssueDdt("DRO-2026-0001", Moment, /*lang=json,strict*/ "{\"number\":\"DRO-2026-0001\"}");

        Assert.Equal((DropshipStatuses.DdtIssued, "DRO-2026-0001", Moment, /*lang=json,strict*/ "{\"number\":\"DRO-2026-0001\"}"), (dropship.Status, dropship.DdtNumber, dropship.DdtIssuedAt, dropship.DdtPayload));
    }

    [Fact]
    public void IssueDdt_KeepsAStatusThatMovedOn()
    {
        var dropship = New();
        dropship.RecordDelivery(false, Moment, null, null, Moment, "DSB-1");

        dropship.IssueDdt("DRO-1", Moment, "{}");

        Assert.Equal(DropshipStatuses.PartiallyDelivered, dropship.Status);
    }

    [Fact]
    public void RecordDelivery_ACompleteDeliveryAuthorizesTheBillingOnce()
    {
        var dropship = New();
        var later = Moment.AddDays(1);

        dropship.RecordDelivery(true, Moment, " POD-1 ", " SHIP-1 ", Moment, "DSB-PO-1");
        dropship.RecordDelivery(true, later, null, null, later, "DSB-OTHER");

        Assert.Equal((DropshipStatuses.Delivered, later, "POD-1", "SHIP-1"), (dropship.Status, dropship.DeliveredAt, dropship.DeliveryProofReference, dropship.SupplierShipmentReference));
        Assert.Equal((true, Moment, "DSB-PO-1"), (dropship.BillingAuthorized, dropship.BillingAuthorizedAt, dropship.BillingAuthorizationReference));
    }

    [Fact]
    public void RecordDelivery_APartialDeliveryIsPartiallyDelivered()
    {
        var dropship = New();

        dropship.RecordDelivery(false, Moment, null, null, Moment, "DSB-1");

        Assert.Equal((DropshipStatuses.PartiallyDelivered, null, null), (dropship.Status, dropship.DeliveryProofReference, dropship.SupplierShipmentReference));
    }

    [Fact]
    public void Statuses_AreTheLaravelValues() =>
        Assert.Equal(new[] { "pending", "ddt_issued", "partially_delivered", "delivered" }, new[] { DropshipStatuses.Pending, DropshipStatuses.DdtIssued, DropshipStatuses.PartiallyDelivered, DropshipStatuses.Delivered });

    private static PurchaseOrderDropship New() =>
        new(Guid.NewGuid(), Guid.NewGuid(), " Final Customer ", "Via Roma", "6900", "Lugano", "ch");
}
