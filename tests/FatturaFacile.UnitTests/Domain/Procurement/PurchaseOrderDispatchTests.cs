// <copyright file="PurchaseOrderDispatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderDispatchTests
{
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsSentWithTheGivenChannelAndReference()
    {
        var order = Guid.NewGuid();

        var dispatch = new PurchaseOrderDispatch(order, "email", "EMAIL-PO-1-AB", At);

        Assert.Equal((order, "email", "EMAIL-PO-1-AB", At, PurchaseOrderDispatch.SentStatus), (dispatch.PurchaseOrderId, dispatch.Channel, dispatch.MessageReference, dispatch.DispatchedAt, dispatch.Status));
        Assert.Null(dispatch.Recipient);
    }

    [Fact]
    public void Constructor_RefusesAnUnknownChannelAndABlankReference()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderDispatch(Guid.NewGuid(), "fax", "REF", At));
        _ = Assert.Throws<ArgumentException>(() => new PurchaseOrderDispatch(Guid.NewGuid(), "pdf", " ", At));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var dispatch = new PurchaseOrderDispatch(Guid.NewGuid(), "pdf", "REF", At);
        var tenant = Guid.NewGuid();

        dispatch.AssignTenant(tenant);

        Assert.Equal(tenant, dispatch.TenantId);
    }

    [Fact]
    public void Describe_StoresTheRecipientTheUserAndTheMetadata()
    {
        var dispatch = new PurchaseOrderDispatch(Guid.NewGuid(), "email", "REF", At);
        var user = Guid.NewGuid();

        dispatch.Describe(" buyer@acme.test ", user, /*lang=json,strict*/ "{\"po_status\":\"sent\"}");

        Assert.Equal(("buyer@acme.test", user, /*lang=json,strict*/ "{\"po_status\":\"sent\"}"), (dispatch.Recipient, dispatch.DispatchedBy, dispatch.Metadata));
        dispatch.Describe(" ", null, null);
        Assert.Null(dispatch.Recipient);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => dispatch.Describe(new string('x', PurchaseOrderDispatch.RecipientMaxLength + 1), null, null));
    }
}
