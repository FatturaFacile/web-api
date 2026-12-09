// <copyright file="SdiSalesInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.UnitTests.Application.Sdi;

/// <summary>
/// The rules of the sales invoice SDI routes.
/// </summary>
public sealed class SdiSalesInvoiceTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void RecordDraft_KeepsTheFileAsADraft()
    {
        var metadata = new SdiInvoiceMetadata(Guid.CreateVersion7());

        metadata.RecordDraft("FPR12", "IT1_00001.xml", "<x/>");

        Assert.Equal(SdiInvoiceStatuses.Draft, metadata.SdiStatus);
        Assert.Equal("<x/>", metadata.XmlContent);
        Assert.False(metadata.IsAlreadyTransmitted(Now));
    }

    [Fact]
    public void IsAlreadyTransmitted_TakesOverAStaleClaimOnly()
    {
        var metadata = new SdiInvoiceMetadata(Guid.CreateVersion7());

        metadata.Claim("FPR12", "IT1_00001.xml", Now);

        Assert.True(metadata.IsAlreadyTransmitted(Now.AddMinutes(14)));
        Assert.False(metadata.IsAlreadyTransmitted(Now.AddMinutes(16)));

        metadata.RecordSent("SDI-1", "<x/>", Now);

        Assert.True(metadata.IsAlreadyTransmitted(Now.AddDays(1)));

        metadata.RecordFailure("<x/>");

        Assert.False(metadata.IsAlreadyTransmitted(Now));
    }

    [Fact]
    public void BulkValidator_AcceptsDistinctIdentifiers() =>
        Assert.True(new TransmitInvoicesToSdiCommandValidator()
            .Validate(new TransmitInvoicesToSdiCommand([Guid.NewGuid().ToString(), Guid.NewGuid().ToString()])).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void BulkValidator_BoundsTheNumberOfInvoices(int count)
    {
        var result = new TransmitInvoicesToSdiCommandValidator()
            .Validate(new TransmitInvoicesToSdiCommand([.. Enumerable.Range(0, count).Select(_ => Guid.NewGuid().ToString())]));

        Assert.Equal("invoice_ids", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void BulkValidator_NamesEveryBadItem()
    {
        var id = Guid.NewGuid().ToString();

        var missing = new TransmitInvoicesToSdiCommandValidator().Validate(new TransmitInvoicesToSdiCommand(null));
        var items = new TransmitInvoicesToSdiCommandValidator().Validate(new TransmitInvoicesToSdiCommand([id, id, "x"]));

        Assert.Equal("invoice_ids", Assert.Single(missing.Errors).PropertyName);
        Assert.Equal(["invoice_ids.1", "invoice_ids.2"], items.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("fr", "AUTH", true)]
    [InlineData("es", null, false)]
    [InlineData(null, "123456789012345678901234567890123456789012345678901", false)]
    public void CustomsValidator_ChecksTheLanguageAndTheNumber(string? locale, string? number, bool valid)
    {
        var command = new EvaluateCustomsOriginCommand(Guid.NewGuid()) { Locale = locale, CustomsAuthNumber = number };

        Assert.Equal(valid, new EvaluateCustomsOriginCommandValidator().Validate(command).IsValid);
    }
}
