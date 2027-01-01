// <copyright file="ProcurementApprovalDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementApprovalDomainTests
{
    private static readonly DateTime s_now = new(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(true, PassiveInvoiceStatuses.ApprovalApproved)]
    [InlineData(false, PassiveInvoiceStatuses.ApprovalRejected)]
    public void DecideApproval_MovesAnInvoiceInApproval(bool approved, string expected)
    {
        var invoice = InApproval();

        invoice.DecideApproval(approved, s_now);

        Assert.Equal((expected, s_now), (invoice.ApprovalStatus, invoice.ApprovalDecidedAt));
    }

    [Fact]
    public void DecideApproval_DoesNotMoveAnInvoiceThatIsNotInApproval()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", new DateOnly(2027, 1, 1));

        invoice.DecideApproval(approved: false, s_now);

        Assert.Equal(PassiveInvoiceStatuses.ApprovalNotRequired, invoice.ApprovalStatus);
    }

    [Fact]
    public void ResetApproval_GivesTheInvoiceBackToPending()
    {
        var invoice = InApproval();

        invoice.ResetApproval();

        Assert.Equal(PassiveInvoiceStatuses.ApprovalPending, invoice.ApprovalStatus);
    }

    [Fact]
    public void Makers_RoundTripThroughTheContext()
    {
        var maker = Guid.NewGuid();
        var context = new JsonObject();

        WorkflowMakers.Write(context, [maker, maker]);

        Assert.Equal(maker, Assert.Single(WorkflowMakers.Read(context.ToJsonString())));
    }

    private static PassiveInvoice InApproval()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", new DateOnly(2027, 1, 1));
        invoice.StartApproval(costCenterId: null, Guid.NewGuid());
        return invoice;
    }
}
