// <copyright file="FiscalClosureRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.UnitTests.FiscalPrinters;

/// <summary>The totals and reports of a Z closure, and the signature of the terminal callback.</summary>
public sealed class FiscalClosureRulesTests
{
    /// <summary>A sale adds to the day, a return subtracts.</summary>
    [Fact]
    public void Totals_NetReturnsAgainstSales()
    {
        var totals = ZClosureCalculator.Totals(
            [Emission(FiscalDocumentTypes.SaleReceipt, 122m, 100m), Emission(FiscalDocumentTypes.ReturnReceipt, 24.4m, 20m)],
            zReportNumber: 4);

        Assert.Equal(4, totals.ZReportNumber);
        Assert.Equal(1, totals.ReceiptsCount);
        Assert.Equal(1, totals.ReturnsCount);
        Assert.Equal(97.6m, totals.TotalAmount);
        Assert.Equal(97.6m, totals.TotalCash);
        var row = Assert.Single(totals.VatBreakdown);
        Assert.Equal(80m, row.Net);
        Assert.Equal(17.6m, row.Vat);
    }

    /// <summary>Italy gets the COR10 document, Switzerland the daily closure report.</summary>
    /// <param name="country">The country.</param>
    /// <param name="marker">What the document holds.</param>
    [Theory]
    [InlineData("IT", "versione=\"COR10\"")]
    [InlineData("CH", "<DailyClosure country=\"CH\">")]
    public void Report_FollowsTheCountry(string country, string marker)
    {
        var device = new FiscalPrinterDevice { CountryCode = country, Name = "Counter" };
        var totals = ZClosureCalculator.Totals([Emission(FiscalDocumentTypes.SaleReceipt, 122m, 100m)], zReportNumber: 1);

        var xml = ClosureXmlBuilder.Build(device, new DateOnly(2026, 3, 1), totals);

        Assert.Contains(marker, xml, StringComparison.Ordinal);
        Assert.Contains("122.00", xml, StringComparison.Ordinal);
    }

    /// <summary>A Z report of the printer is read; a refusal is an error.</summary>
    [Fact]
    public void PrinterReport_IsRead()
    {
        var builder = new CustomProtocolBuilder();

        var totals = builder.ParseZReport(
            "<CustomResponse success=\"true\"><addInfo><zRepNumber>12</zRepNumber><receipts>2</receipts><total>12.20</total><vat rate=\"22\" net=\"10\" vat=\"2.2\" gross=\"12.2\"/></addInfo></CustomResponse>");

        Assert.Equal(12, totals.ZReportNumber);
        Assert.Equal(12.2m, totals.TotalAmount);
        Assert.Equal(22m, Assert.Single(totals.VatBreakdown).Rate);
        _ = Assert.Throws<FieldRuleViolationException>(() => builder.ParseZReport("<CustomResponse success=\"false\"/>"));
    }

    /// <summary>The signature binds the body to one payment and expires.</summary>
    [Fact]
    public void Signature_IsBoundToPaymentAndTime()
    {
        var id = Guid.CreateVersion7();
        var body = Encoding.UTF8.GetBytes(/*lang=json,strict*/ "{\"status\":\"Approved\"}");
        var now = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        var timestamp = new DateTimeOffset(now).ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
        var signature = TerminalCallbackSignature.Sign("secret", timestamp, id, body);
        var bare = new ReceiveTerminalCallbackCommand(id, body, signature, timestamp);

        Assert.True(TerminalCallbackSignature.IsGenuine("secret", bare, now, 300));
        Assert.False(TerminalCallbackSignature.IsGenuine("secret", bare with { Id = Guid.CreateVersion7() }, now, 300));
        Assert.False(TerminalCallbackSignature.IsGenuine("secret", bare, now.AddMinutes(10), 300));
        Assert.False(TerminalCallbackSignature.IsGenuine("other", bare, now, 300));
        Assert.False(TerminalCallbackSignature.IsGenuine("secret", bare with { Timestamp = null }, now, 300));
    }

    /// <summary>Only the last four digits of a card are kept.</summary>
    /// <param name="pan">The input.</param>
    /// <param name="masked">The output.</param>
    [Theory]
    [InlineData("4111111111114242", "************4242")]
    [InlineData("XXXX-4242", "4242")]
    [InlineData("none", null)]
    public void CardNumber_IsMasked(string pan, string? masked) => Assert.Equal(masked, CardNumberMask.Of(pan));

    private static FiscalReceiptEmission Emission(string type, decimal gross, decimal net) => new()
    {
        DocumentType = type,
        TotalAmount = gross,
        CashAmount = gross,
        VatBreakdownJson = FiscalJson.Write(new[] { new VatBreakdownRow(22m, Nature: null, Department: 1, net, gross - net, gross) }),
    };
}
