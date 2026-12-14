// <copyright file="RmaEngineEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.UnitTests.Domain.RmaEngine;

public sealed class RmaEngineEntitiesTests
{
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Statuses_FollowTheLaravelLifecycle()
    {
        Assert.Equal(["approved", "rejected"], RmaEngineStatuses.From(RmaEngineStatuses.Requested));
        Assert.Equal(["in_transit", "received"], RmaEngineStatuses.From(RmaEngineStatuses.Approved));
        Assert.Equal(["received"], RmaEngineStatuses.From(RmaEngineStatuses.InTransit));
        Assert.Equal(["inspected"], RmaEngineStatuses.From(RmaEngineStatuses.Received));
        Assert.Equal(["settled"], RmaEngineStatuses.From(RmaEngineStatuses.Inspected));
        Assert.Empty(RmaEngineStatuses.From(RmaEngineStatuses.Settled));
        Assert.Empty(RmaEngineStatuses.From(RmaEngineStatuses.Rejected));
        Assert.Empty(RmaEngineStatuses.From("lost"));
        Assert.True(RmaEngineStatuses.CanMove(RmaEngineStatuses.Approved, RmaEngineStatuses.InTransit));
        Assert.False(RmaEngineStatuses.CanMove(RmaEngineStatuses.Requested, RmaEngineStatuses.Received));
        Assert.True(RmaEngineStatuses.IsValid("in_transit"));
        Assert.False(RmaEngineStatuses.IsValid("lost"));
        Assert.False(RmaEngineStatuses.IsValid(null));
        Assert.Equal(7, RmaEngineStatuses.All.Count);
        Assert.Equal(["pending_approval", "in_transit", "awaiting_inspection", "ready_for_settlement"], RmaEngineStatuses.Stages.Keys);
        Assert.Equal(["approved", "in_transit"], RmaEngineStatuses.Stages["in_transit"]);
    }

    [Fact]
    public void Reasons_SplitCommercialAndWarrantyBoundReturns()
    {
        Assert.True(RmaEngineReasons.IsCommercial(RmaEngineReasons.CustomerRemorse));
        Assert.False(RmaEngineReasons.IsCommercial(RmaEngineReasons.Defective));
        Assert.True(RmaEngineReasons.IsWarrantyBound(RmaEngineReasons.Defective));
        Assert.True(RmaEngineReasons.IsWarrantyBound(RmaEngineReasons.WarrantyClaim));
        Assert.False(RmaEngineReasons.IsWarrantyBound(RmaEngineReasons.WrongItemSent));
        Assert.Equal(5, RmaEngineReasons.All.Count);
        Assert.Equal(["portal", "ecommerce", "pos", "b2b_call"], RmaEngineChannels.All);
        Assert.Equal(["invoice", "sales_order"], RmaEngineSourceTypes.All);
        Assert.Equal(["IT", "CH"], RmaEngineCountries.All);
        Assert.Equal("CH", RmaEngineCountries.FromJurisdiction(" ch "));
        Assert.Equal("IT", RmaEngineCountries.FromJurisdiction("DE"));
        Assert.Equal("IT", RmaEngineCountries.FromJurisdiction(null));
    }

    [Fact]
    public void Carriers_HaveNamesDigitsAndTrackingPages()
    {
        Assert.Equal(["swiss_post", "dhl", "brt", "gls"], RmaEngineCarriers.All);
        Assert.True(RmaEngineCarriers.IsSupported("dhl"));
        Assert.False(RmaEngineCarriers.IsSupported("ups"));
        Assert.False(RmaEngineCarriers.IsSupported(null));
        Assert.Equal("Swiss Post", RmaEngineCarriers.NameOf("swiss_post"));
        Assert.Equal("UPS", RmaEngineCarriers.NameOf("ups"));
        Assert.Equal([16, 10, 12, 11], RmaEngineCarriers.All.Select(RmaEngineCarriers.DigitsOf));
        Assert.All(RmaEngineCarriers.All, code => Assert.StartsWith("https://", RmaEngineCarriers.TrackingUrl(code, "A 1").AbsoluteUri, StringComparison.Ordinal));
        Assert.EndsWith("A%201", RmaEngineCarriers.TrackingUrl("gls", "A 1").AbsoluteUri, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => RmaEngineCarriers.NameOf(null!));
    }

    [Fact]
    public void Authorization_FollowsItsLifecycleAndKeepsTheLabel()
    {
        var customer = Guid.NewGuid();
        var rma = new RmaAuthorization(customer, "RMA-2026-00001", "portal", "CH", "CHF", At);
        var invoice = Guid.NewGuid();
        var legal = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        rma.AssignTenant(Guid.NewGuid());
        rma.SetSource(invoice, null, legal);
        rma.Describe("  Box damaged ", windowOverridden: true, "dhl");
        rma.SetWarehouse(warehouse);
        rma.SetWarehouse(null);

        Assert.Equal(("requested", customer, invoice, legal, "Box damaged", true, "dhl", warehouse), (rma.Status, rma.CustomerId, rma.OriginalSalesInvoiceId, rma.LegalEntityId, rma.Notes, rma.WindowOverridden, rma.CarrierCode, rma.WarehouseId));
        Assert.Equal(("RMA-2026-00001", "portal", "CH", "CHF", At), (rma.RmaNumber, rma.ReturnChannel, rma.FiscalCountry, rma.Currency, rma.RequestedAt));

        rma.MoveTo(RmaEngineStatuses.Approved, At.AddHours(1));
        rma.AttachLabel("dhl", "1234567890", "RMA-2026-00001", "/api/v1/rma-engine/rmas/x/label");
        rma.MoveTo(RmaEngineStatuses.InTransit, At.AddHours(2));
        rma.MoveTo(RmaEngineStatuses.Received, At.AddHours(3));
        rma.MoveTo(RmaEngineStatuses.Inspected, At.AddHours(4));
        rma.MoveTo(RmaEngineStatuses.Settled, At.AddHours(5));
        rma.RecordSettlement(12.5m, /*lang=json,strict*/ "{\"credit_note\":true}");

        Assert.Equal((At.AddHours(1), At.AddHours(2), At.AddHours(3), At.AddHours(4), At.AddHours(5), null), (rma.ApprovedAt, rma.InTransitAt, rma.ReceivedAt, rma.InspectedAt, rma.SettledAt, rma.RejectedAt));
        Assert.Equal(("1234567890", "RMA-2026-00001", 12.5m, /*lang=json,strict*/ "{\"credit_note\":true}"), (rma.TrackingNumber, rma.RmaBarcode, rma.TotalRefundAmount, rma.SettlementSummary));
        Assert.Throws<InvalidOperationException>(() => rma.MoveTo(RmaEngineStatuses.Approved, At));
        Assert.Throws<ArgumentOutOfRangeException>(() => rma.RecordSettlement(-1m, null));
    }

    [Fact]
    public void Authorization_CanBeRefusedOnlyWhileRequested()
    {
        var rma = new RmaAuthorization(Guid.NewGuid(), "RMA-2026-00002", "pos", "IT", "EUR", At);

        rma.Reject("Out of policy", At);

        Assert.Equal(("rejected", "Out of policy", At), (rma.Status, rma.RejectionReason, rma.RejectedAt));
        Assert.Throws<InvalidOperationException>(() => rma.Reject("Again", At));
        Assert.Throws<ArgumentException>(() => new RmaAuthorization(Guid.NewGuid(), "RMA-2026-00003", "pos", "IT", "EUR", At).Reject(" ", At));
    }

    [Fact]
    public void Line_KeepsQuantitiesTraceabilityAndTerms()
    {
        var line = new RmaAuthorizationLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 3m, 90m, 22m, "customer_remorse");
        var invoiceLine = Guid.NewGuid();
        var lot = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        line.AssignTenant(Guid.NewGuid());
        line.SetSources(invoiceLine, null);
        line.SetTraceability("L-1", "SN-1", lot, supplier);
        line.SetTerms(10m, "[]");
        line.Approve(2m);
        line.RecordReceipt(1m);

        Assert.Equal((invoiceLine, null, "L-1", "SN-1", lot, supplier), (line.OriginalInvoiceLineId, line.OriginalOrderLineId, line.LotNumber, line.SerialNumber, line.LotOrSerialId, line.SupplierId));
        Assert.Equal((3m, 2m, 1m, 90m, 22m, 10m, "[]"), (line.RequestedQty, line.ApprovedQty, line.ReceivedQty, line.UnitPrice, line.TaxRate, line.RestockingFeePercent, line.PhotoAttachments));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.Approve(4m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.Approve(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordReceipt(3m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetTerms(101m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RmaAuthorizationLine(Guid.NewGuid(), Guid.NewGuid(), "x", 0m, 1m, 22m, "defective"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RmaAuthorizationLine(Guid.NewGuid(), Guid.NewGuid(), "x", 1m, -1m, 22m, "defective"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RmaAuthorizationLine(Guid.NewGuid(), Guid.NewGuid(), "x", 1m, 1m, 101m, "defective"));
    }

    [Fact]
    public void Policy_StartsWithTheDefaultsAndIsRevised()
    {
        var policy = new RmaPolicy("IT");
        var legal = Guid.NewGuid();

        Assert.Equal((30, 24, 0m, null, true, true), (policy.ReturnWindowDays, policy.WarrantyMonths, policy.RestockingFeePercent, policy.DefaultCarrierCode, policy.RequireLotMatch, policy.IsActive));

        policy.AssignTenant(Guid.NewGuid());
        policy.SetLegalEntity(legal);
        policy.Revise("CH", 14, 12, 7.5m, "gls", requireLotMatch: false, isActive: false);

        Assert.Equal((legal, "CH", 14, 12, 7.5m, "gls", false, false), (policy.LegalEntityId, policy.FiscalCountry, policy.ReturnWindowDays, policy.WarrantyMonths, policy.RestockingFeePercent, policy.DefaultCarrierCode, policy.RequireLotMatch, policy.IsActive));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.Revise("IT", RmaPolicy.WindowDaysMax + 1, 12, 0m, null, true, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.Revise("IT", 10, RmaPolicy.WarrantyMonthsMax + 1, 0m, null, true, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.Revise("IT", 10, 12, 100.01m, null, true, true));
    }

    [Fact]
    public void HistoryAndDocuments_KeepWhatTheyRecord()
    {
        var rma = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var entry = new RmaStatusHistoryEntry(rma, null, "requested", actor, " first ", /*lang=json,strict*/ "{\"a\":1}");
        var document = new RmaLinkedDocument(rma, RmaEngineDocumentTypes.CreditNote, "CN-1", /*lang=json,strict*/ "{\"b\":2}");
        var line = Guid.NewGuid();
        var linked = Guid.NewGuid();
        entry.AssignTenant(Guid.NewGuid());
        document.AssignTenant(Guid.NewGuid());
        document.Link(line, linked, 9.9m);

        Assert.Equal((rma, null, "requested", actor, "first", /*lang=json,strict*/ "{\"a\":1}"), (entry.RmaId, entry.FromStatus, entry.ToStatus, entry.ActorId, entry.Note, entry.Metadata));
        Assert.Equal((rma, "credit_note", "CN-1", /*lang=json,strict*/ "{\"b\":2}", line, linked, 9.9m), (document.RmaId, document.DocumentType, document.Reference, document.Meta, document.RmaLineId, document.DocumentId, document.Amount));
    }
}
