// <copyright file="XmlFiscalProtocolBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>The XML dialects of Epson, Custom and RCH: the documents they write and the answers they read.</summary>
public sealed class XmlFiscalProtocolBuilderTests
{
    private readonly EpsonFiscalXmlBuilder _epson = new();
    private readonly CustomProtocolBuilder _custom = new();
    private readonly RchProtocolBuilder _rch = new();

    [Fact]
    public void Builders_NameTheirDriver()
    {
        Assert.Equal(FiscalDriverProtocols.EpsonFiscalXml, _epson.Protocol);
        Assert.Equal(FiscalDriverProtocols.CustomProtocol, _custom.Protocol);
        Assert.Equal(FiscalDriverProtocols.RchProtocol, _rch.Protocol);
        Assert.True(_epson.ReportsZClosure);
    }

    [Fact]
    public void Epson_WritesASaleWithEveryOptionalCommand()
    {
        var xml = _epson.BuildReceipt(FiscalReceiptSamples.Full(FiscalDocumentTypes.SaleReceipt), FiscalReceiptSamples.Device());

        var commands = XDocument.Parse(xml).Descendants("printerFiscalReceipt").Single().Elements().ToList();
        Assert.Equal(
            ["beginFiscalReceipt", "printRecMessage", "printRecItem", "printRecItem", "printRecMessage", "printRecLotteryID", "printBarCode", "printRecTotal", "printRecTotal", "endFiscalReceipt"],
            commands.Select(c => c.Name.LocalName));
        Assert.Equal("Ref \"17\"", commands[1].Attribute("message")!.Value);
        Assert.Equal(("Coffee & \"cake\"", "1220", "3"), (commands[2].Attribute("description")!.Value, commands[2].Attribute("unitPrice")!.Value, commands[2].Attribute("department")!.Value));
        Assert.Equal(("Water x2", "1100", "1"), (commands[3].Attribute("description")!.Value, commands[3].Attribute("unitPrice")!.Value, commands[3].Attribute("department")!.Value));
        Assert.Equal("CF/PIVA CF<01>", commands[4].Attribute("message")!.Value);
        Assert.Equal("ABC123", commands[6].Attribute("code")!.Value);
        Assert.Equal(("1320", "0"), (commands[7].Attribute("payment")!.Value, commands[7].Attribute("paymentType")!.Value));
        Assert.Equal(("1000", "2"), (commands[8].Attribute("payment")!.Value, commands[8].Attribute("paymentType")!.Value));
    }

    [Theory]
    [InlineData(FiscalDocumentTypes.VoidReceipt)]
    [InlineData(FiscalDocumentTypes.ReturnReceipt)]
    public void Epson_WritesARefundWithoutOptionalCommands(string documentType)
    {
        var xml = _epson.BuildReceipt(FiscalReceiptSamples.Receipt(documentType, lines: FiscalReceiptSamples.Water), FiscalReceiptSamples.Device());

        var commands = XDocument.Parse(xml).Descendants("printerFiscalReceipt").Single().Elements().Select(c => c.Name.LocalName);
        Assert.Equal(["beginFiscalReceipt", "printRecRefund", "endFiscalReceipt"], commands);
    }

    [Theory]
    [InlineData(1d, 38)]
    [InlineData(12345.6789, 46)]
    public void Epson_CutsLongDescriptions(double quantity, int expectedLength)
    {
        var line = new ReceiptLine(new string('a', 60), (decimal)quantity, 1m, 22m);

        var xml = _epson.BuildReceipt(FiscalReceiptSamples.Receipt(FiscalDocumentTypes.SaleReceipt, lines: line), FiscalReceiptSamples.Device());

        var description = XDocument.Parse(xml).Descendants("printRecItem").Single().Attribute("description")!.Value;
        Assert.Equal(expectedLength, description.Length);
    }

    [Fact]
    public void Epson_WritesTheClosureAndStatusRequests()
    {
        var closure = XDocument.Parse(_epson.BuildZClosure(FiscalReceiptSamples.Device(), new DateOnly(2026, 3, 2)));
        var status = XDocument.Parse(_epson.BuildStatusRequest());

        Assert.Equal("Chiusura 2026-03-02", closure.Descendants("displayText").Single().Attribute("data")!.Value);
        Assert.Single(closure.Descendants("printZReport"));
        Assert.Single(status.Descendants("queryPrinterStatus"));
    }

    [Theory]
    [InlineData(FiscalDocumentTypes.SaleReceipt, "sale", false)]
    [InlineData(FiscalDocumentTypes.VoidReceipt, "void", true)]
    [InlineData(FiscalDocumentTypes.ReturnReceipt, "return", true)]
    public void Custom_ReferencesTheOriginalOnlyForCorrections(string documentType, string type, bool referenced)
    {
        var xml = XDocument.Parse(_custom.BuildReceipt(FiscalReceiptSamples.Full(documentType), FiscalReceiptSamples.Device()));

        var receipt = xml.Root!.Element("Receipt")!;
        Assert.Equal((type, "23.20"), (receipt.Attribute("type")!.Value, receipt.Attribute("total")!.Value));
        Assert.Equal(referenced, receipt.Element("Reference") is not null);
        Assert.Equal(["3", "1"], receipt.Elements("Item").Select(i => i.Attribute("department")!.Value));
        Assert.Equal(["13.20", "10.00"], receipt.Elements("Payment").Select(p => p.Attribute("amount")!.Value));
        Assert.Equal("ABC123", receipt.Element("Lottery")!.Attribute("code")!.Value);
        Assert.Equal("CF<01>", receipt.Element("Customer")!.Attribute("taxId")!.Value);
        if (referenced)
        {
            var reference = receipt.Element("Reference")!;
            Assert.Equal(("RT<1>", "2026-03-01", "4", "17"), (reference.Attribute("rtSerial")!.Value, reference.Attribute("date")!.Value, reference.Attribute("zNumber")!.Value, reference.Attribute("receiptNumber")!.Value));
        }
    }

    [Fact]
    public void Custom_OmitsTheAbsentParts()
    {
        var xml = XDocument.Parse(_custom.BuildReceipt(FiscalReceiptSamples.Receipt(FiscalDocumentTypes.VoidReceipt, lines: FiscalReceiptSamples.Coffee), FiscalReceiptSamples.Device()));

        Assert.Equal(["Item"], xml.Root!.Element("Receipt")!.Elements().Select(e => e.Name.LocalName));
        Assert.Contains("date=\"2026-03-02\"", _custom.BuildZClosure(FiscalReceiptSamples.Device(), new DateOnly(2026, 3, 2)), StringComparison.Ordinal);
        Assert.Contains("<Status/>", _custom.BuildStatusRequest(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(FiscalDocumentTypes.SaleReceipt, "sale")]
    [InlineData(FiscalDocumentTypes.VoidReceipt, "void")]
    [InlineData(FiscalDocumentTypes.ReturnReceipt, "return")]
    public void Rch_FramesEveryRow(string documentType, string type)
    {
        var payload = _rch.BuildReceipt(FiscalReceiptSamples.Full(documentType), FiscalReceiptSamples.Device());

        Assert.Equal(RchProtocolBuilder.Xon, payload[0]);
        Assert.Equal(RchProtocolBuilder.Xoff, payload[^1]);
        var document = XDocument.Parse(payload[1..^1]).Root!.Element("Document")!;
        Assert.Equal((type, "23.20"), (document.Attribute("type")!.Value, document.Attribute("total")!.Value));
        Assert.Equal(
            ["reference", "item", "item", "customer", "lottery", "barcode", "payment", "payment"],
            document.Elements("Row").Select(r => r.Attribute("type")!.Value));
    }

    [Fact]
    public void Rch_OmitsTheAbsentRows()
    {
        var payload = _rch.BuildReceipt(FiscalReceiptSamples.Receipt(FiscalDocumentTypes.SaleReceipt, lines: FiscalReceiptSamples.Coffee), FiscalReceiptSamples.Device());
        var closure = _rch.BuildZClosure(FiscalReceiptSamples.Device(), new DateOnly(2026, 3, 2));
        var status = _rch.BuildStatusRequest();

        Assert.Equal(["item"], XDocument.Parse(payload[1..^1]).Descendants("Row").Select(r => r.Attribute("type")!.Value));
        Assert.Equal("2026-03-02", XDocument.Parse(closure[1..^1]).Descendants("Report").Single().Attribute("date")!.Value);
        Assert.Single(XDocument.Parse(status[1..^1]).Descendants("Status"));
    }

    [Fact]
    public void ZReport_IsReadFromInsideTheSoapEnvelope()
    {
        const string Raw = "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body><response success=\"TRUE\" status=\"0\"><addInfo>"
            + "<zRepNumber>12</zRepNumber><receipts>5</receipts><voids>1</voids><returns>2</returns><cash>10.50</cash><electronic>20.00</electronic><total>30.50</total>"
            + "<vat rate=\"22\" nature=\"\" department=\"1\" net=\"25.00\" vat=\"5.50\" gross=\"30.50\"/>"
            + "<vat rate=\"0\" nature=\"N4\" department=\"x\" net=\"abc\" vat=\"0\" gross=\"0\"/>"
            + "</addInfo></response></s:Body></s:Envelope>";

        var report = _epson.ParseZReport(Raw);

        Assert.Equal((12, 5, 1, 2), (report.ZReportNumber, report.ReceiptsCount, report.VoidsCount, report.ReturnsCount));
        Assert.Equal((10.50m, 20m, 30.50m), (report.TotalCash, report.TotalElectronic, report.TotalAmount));
        Assert.Equal(new VatBreakdownRow(22m, null, 1, 25m, 5.50m, 30.50m), report.VatBreakdown[0]);
        Assert.Equal(new VatBreakdownRow(0m, "N4", null, 0m, 0m, 0m), report.VatBreakdown[1]);
    }

    [Fact]
    public void ZReport_DefaultsTheMissingFigures()
    {
        var report = _custom.ParseZReport("<CustomResponse success=\"true\"><addInfo><zRepNumber>1</zRepNumber></addInfo></CustomResponse>");

        Assert.Equal((1, 0, 0, 0, 0m), (report.ZReportNumber, report.ReceiptsCount, report.VoidsCount, report.ReturnsCount, report.TotalAmount));
        Assert.Empty(report.VatBreakdown);
    }

    [Theory]
    [InlineData("", "invalid_response")]
    [InlineData("<broken", "invalid_response")]
    [InlineData("<response success=\"false\" status=\"E42\"/>", "E42")]
    [InlineData("<response success=\"false\"><addInfo><message>Paper out</message></addInfo></response>", "Paper out")]
    [InlineData("<response success=\"true\"><addInfo/></response>", "invalid_response")]
    [InlineData("<response><addInfo><zRepNumber>1</zRepNumber></addInfo></response>", "invalid_response")]
    public void ZReport_ARefusalCarriesTheMessageOfTheDevice(string raw, string message)
    {
        var refused = Assert.Throws<FieldRuleViolationException>(() => _epson.ParseZReport(raw));

        Assert.Equal(("fiscal_z_closure_refused", "fiscal_device_id"), (refused.Code, refused.Field));
        Assert.Equal(message, refused.Parameters["message"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("\u0011\u0013")]
    [InlineData("<response/>")]
    [InlineData("not xml")]
    public void ReceiptResponse_WithoutASuccessFlagIsNotUnderstood(string? raw)
    {
        var result = _epson.ParseReceiptResponse(raw!);

        Assert.Equal(new DeviceReceiptResult(Understood: false, Accepted: false), result);
    }

    [Fact]
    public void ReceiptResponse_IsReadThroughTheControlCharactersOfTheFrame()
    {
        const string Raw = "\u0011<?xml version=\"1.0\"?><RchResponse success=\"true\">\r\n\t<addInfo><fiscalReceiptNumber>7</fiscalReceiptNumber><zRepNumber>3</zRepNumber></addInfo></RchResponse>\u0013";

        var result = _rch.ParseReceiptResponse(Raw);

        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: true, 7, 3), result);
    }

    [Theory]
    [InlineData("<response success=\"false\" status=\"E1\"/>", "E1")]
    [InlineData("<response success=\"false\" status=\"E1\"><addInfo><message>No paper</message></addInfo></response>", "No paper")]
    public void ReceiptResponse_ARefusalKeepsTheReason(string raw, string message)
    {
        var result = _epson.ParseReceiptResponse(raw);

        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: false, Message: message), result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("<response success=\"false\"/>")]
    [InlineData("<response success=\"true\"/>")]
    [InlineData("<response success=\"true\"><addInfo><deviceStatus>Sleeping</deviceStatus><firmware></firmware></addInfo></response>")]
    public void Status_AnUnclearAnswerIsAnError(string raw)
    {
        var report = _epson.ParseStatus(raw);

        Assert.Equal(new DeviceStatusReport(FiscalDeviceStatuses.Error, null, 0, PaperOk: true, ZClosureRequired: false), report);
    }

    [Theory]
    [InlineData(FiscalDeviceStatuses.Online, "1.2 <b>", 40, true, false)]
    [InlineData(FiscalDeviceStatuses.PaperOut, null, 90, false, true)]
    public void Status_SimulatedAnswersRoundTrip(string status, string? firmware, int memory, bool paper, bool closureDue)
    {
        var expected = new DeviceStatusReport(status, firmware, memory, paper, closureDue);

        Assert.Equal(expected, _epson.ParseStatus(_epson.SimulateStatusResponse(expected)));
        Assert.Equal(expected, _custom.ParseStatus(_custom.SimulateStatusResponse(expected)));
        Assert.Equal(expected, _rch.ParseStatus(_rch.SimulateStatusResponse(expected)));
    }

    [Fact]
    public void Receipt_SimulatedAnswersRoundTrip()
    {
        var result = _custom.ParseReceiptResponse(_custom.SimulateReceiptResponse(5, 42));

        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: true, 42, 5, "0"), result);
    }
}
