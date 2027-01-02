// <copyright file="SupplierPortalInvoiceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Tests of what a supplier sees of its invoices and of the checks of its inputs.</summary>
public sealed class SupplierPortalInvoiceRulesTests
{
    /// <summary>A new invoice is received and not paid.</summary>
    [Fact]
    public void Mapping_DescribesAReceivedInvoice()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "A-1", new DateOnly(2027, 2, 1));
        invoice.SetAmounts(122m, 100m, 22m, 0m, 0m, 0m);

        var row = PortalInvoiceMapping.ToRow(invoice);
        var timeline = PortalInvoiceMapping.Timeline(invoice, paidAt: null);

        Assert.Equal("received", row.ProcessingStatus);
        Assert.Equal("122.00", row.TotalAmount);
        Assert.Equal(["received", "under_approval", "approved_for_payment", "paid"], timeline.Select(s => s.Step));
        Assert.False(timeline[3].Reached);
    }

    /// <summary>A blocked match is shown as on hold.</summary>
    [Fact]
    public void Mapping_ShowsABlockedInvoiceOnHold()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "A-2", new DateOnly(2027, 2, 1));
        invoice.BlockForMatch("price_variance");

        Assert.Equal("on_hold", PortalInvoiceMapping.ProcessingStatus(invoice));
        Assert.Equal("on_hold", PortalInvoiceMapping.Timeline(invoice, paidAt: null)[2].Step);
    }

    /// <summary>A total, a number, a date and a file are required.</summary>
    [Fact]
    public void Validator_RefusesAnEmptyUpload()
    {
        var input = new PortalInvoiceInput(null, null, null, -1m, null, 0m, "EURO", null, null, null, "a.pdf", ReadOnlyMemory<byte>.Empty);

        var result = new SubmitOwnInvoiceCommandValidator(TimeProvider.System)
            .Validate(new SubmitOwnInvoiceCommand("t", input, new SupplierPortalClient(null, null)));

        Assert.Equal(6, result.Errors.Count);
    }

    /// <summary>A colleague needs a name, an address and a known role.</summary>
    [Fact]
    public void Validator_RefusesAnUnknownRole()
    {
        var command = new InviteOrgUserCommand("t", new OrgUserInput("Pia", "pia@supplier.test", "BOSS", "it-CH"), new SupplierPortalClient(null, null));

        Assert.False(new InviteOrgUserCommandValidator().Validate(command).IsValid);
    }
}
