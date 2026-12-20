// <copyright file="PrintSampleDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The sample documents of the preview: one for every document type, with the company, the customer address and a valid QR-bill.</summary>
public sealed class PrintSampleDataTests
{
    public static TheoryData<string> Types
    {
        get
        {
            var data = new TheoryData<string>();
            foreach (var type in PrintDocumentTypes.All)
            {
                data.Add(type);
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Types))]
    public void EveryDocumentType_HasTheCompanyTheCustomerAndTheBrand(string type)
    {
        var data = PrintSampleData.For(type, "de");

        Assert.Equal("de", data.Language);
        Assert.Equal(type, data.Values["Document.Type"]);
        Assert.Equal("Fattura Facile SA", data.Values["Company.Name"]);
        Assert.Equal("Via Esempio 10", data.Values["Company.Address"]);
        Assert.Equal("Fattura Facile SA", data.Values["Brand.Name"]);
        Assert.Equal("Lugano", data.Values["Document.Customer.City"]);
        Assert.Equal(ItalianCourtesyDdtComplianceStrategy.Disclaimer, data.Values["Legal.CourtesyDisclaimer"]);
    }

    [Theory]
    [InlineData("invoice", 2)]
    [InlineData("quote", 2)]
    [InlineData("delivery_note_ddt", 2)]
    [InlineData("dunning_letter", 1)]
    [InlineData("payslip", 0)]
    [InlineData("zpl_label", 0)]
    [InlineData("funeral_poster", 0)]
    public void TheLines_FollowTheDocumentType(string type, int count) => Assert.Equal(count, PrintSampleData.For(type, "it").Lines.Count);

    [Fact]
    public void TheQuote_HasItsOwnNotes() =>
        Assert.Contains("valid until", PrintSampleData.For("quote", "it").Values["Document.Notes"], StringComparison.Ordinal);

    [Fact]
    public void TheDunningLetter_HasTheOpenInvoiceAndItsReference()
    {
        var data = PrintSampleData.For("dunning_letter", "it");

        Assert.Equal("Invoice 2026-0001", data.Values["Document.Reference"]);
        Assert.Equal("324.30", Assert.Single(data.Lines)["Line.Total"]);
        Assert.Equal("324.30", data.Values["Document.Totals.AmountDue"]);
    }

    [Fact]
    public void ThePayslip_HasTheEmployeeThePeriodAndThePay()
    {
        var values = PrintSampleData.For("payslip", "it").Values;

        Assert.Equal("Giulia Bianchi", values["Payslip.EmployeeName"]);
        Assert.Equal("E-0042", values["Payslip.EmployeeCode"]);
        Assert.Equal("03.2026", values["Payslip.Period"]);
        Assert.Equal("5'200.00", values["Payslip.Gross"]);
        Assert.Equal("1'040.00", values["Payslip.Deductions"]);
        Assert.Equal("4'160.00", values["Payslip.Net"]);
        Assert.Equal("25.03.2026", values["Payslip.PaymentDate"]);
    }

    [Fact]
    public void TheLabel_HasTheItemTheShipToAddressAndTheTrackingCode()
    {
        var values = PrintSampleData.For("zpl_label", "it").Values;

        Assert.Equal("SKU-0001", values["Label.Sku"]);
        Assert.Equal("4006381333931", values["Label.Barcode"]);
        Assert.Equal("Sample Customer AG", values["Label.ShipToName"]);
        Assert.Contains("6900 Lugano", values["Label.ShipToAddress"], StringComparison.Ordinal);
        Assert.Equal("1Z999AA10123456784", values["Label.TrackingCode"]);
    }

    [Fact]
    public void TheFuneralPoster_HasTheNameTheDateAndTheMessage()
    {
        var values = PrintSampleData.For("funeral_poster", "it").Values;

        Assert.Equal("Maria Rossi", values["Document.Customer.Name"]);
        Assert.Equal("12.03.2026", values["Document.Date"]);
        Assert.StartsWith("<p>", values["Document.Notes"], StringComparison.Ordinal);
    }

    [Fact]
    public void TheDeliveryNote_HasTheTransportData()
    {
        var values = PrintSampleData.For("delivery_note_ddt", "it").Values;

        Assert.Equal("12.5", values["Transport.GrossWeight"]);
        Assert.Equal("11.8", values["Transport.NetWeight"]);
        Assert.Equal("16.03.2026 08:30", values["Transport.StartDateTime"]);
        Assert.Equal("Carriage paid", values["Transport.Port"]);
        Assert.Equal("Sample Transport SA", values["Transport.Carrier"]);
    }

    [Theory]
    [InlineData("invoice", true)]
    [InlineData("quote", true)]
    [InlineData("dunning_letter", true)]
    [InlineData("delivery_note_ddt", false)]
    [InlineData("payslip", false)]
    [InlineData("zpl_label", false)]
    [InlineData("funeral_poster", false)]
    public void TheQrBill_IsOnlyOnTheDocumentsThatGetPaid(string type, bool expected) =>
        Assert.Equal(expected, PrintSampleData.For(type, "it").QrBill is not null);

    [Fact]
    public void TheQrBill_IsAValidSwissPaymentPart()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;

        Assert.Empty(SwissQrBillPayloadBuilder.Validate(bill.Request));
        var parsed = SwissQrBillParser.Parse(bill.Payload);
        Assert.Equal("CH4431999123000889012", parsed.Iban);
        Assert.Equal(324.30m, parsed.Amount);
        Assert.Equal("CHF", parsed.Currency);
        Assert.Equal("QRR", bill.Request.ReferenceType);
        Assert.Empty(bill.Labels);
    }

    [Fact]
    public void TheSample_RefusesNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => PrintSampleData.For(null!, "it"));
        _ = Assert.Throws<ArgumentNullException>(() => PrintSampleData.For("invoice", null!));
    }
}
