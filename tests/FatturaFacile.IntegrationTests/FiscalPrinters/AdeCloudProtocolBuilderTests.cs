// <copyright file="AdeCloudProtocolBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>The JSON dialect of the AdE cloud commercial document.</summary>
public sealed class AdeCloudProtocolBuilderTests
{
    private readonly AdeCloudProtocolBuilder _builder = new();

    [Theory]
    [InlineData(FiscalDocumentTypes.SaleReceipt, "VENDITA")]
    [InlineData(FiscalDocumentTypes.VoidReceipt, "ANNULLAMENTO")]
    [InlineData(FiscalDocumentTypes.ReturnReceipt, "RESO")]
    public void Receipt_NamesTheKindAndTheOriginalDocument(string documentType, string kind)
    {
        var receipt = FiscalReceiptSamples.Full(documentType) with { VatBreakdown = [new VatBreakdownRow(22m, null, 3, 10m, 2.2m, 12.2m)] };

        using var json = JsonDocument.Parse(_builder.BuildReceipt(receipt, FiscalReceiptSamples.Device()));

        var root = json.RootElement;
        Assert.Equal(kind, root.GetProperty("tipo_documento").GetString());
        var reference = root.GetProperty("documento_riferimento");
        Assert.Equal("RT<1>", reference.GetProperty("matricola_rt").GetString());
        Assert.Equal("2026-03-01", reference.GetProperty("data").GetString());
        Assert.Equal(4, reference.GetProperty("numero_chiusura").GetInt32());
        Assert.Equal(17, reference.GetProperty("numero_documento").GetInt32());
        Assert.Equal(2, root.GetProperty("righe").GetArrayLength());
        Assert.Equal(12.2m, root.GetProperty("righe")[0].GetProperty("importo_lordo").GetDecimal());
        Assert.Equal(2.2m, root.GetProperty("riepilogo_iva")[0].GetProperty("imposta").GetDecimal());
        Assert.Equal(13.20m, root.GetProperty("pagamenti").GetProperty("contanti").GetDecimal());
        Assert.Equal("ABC123", root.GetProperty("lotteria").GetString());
        Assert.Equal("CF<01>", root.GetProperty("codice_fiscale_cliente").GetString());
    }

    [Fact]
    public void Receipt_WithoutAnOriginalHasNoReference()
    {
        var receipt = FiscalReceiptSamples.Receipt(FiscalDocumentTypes.SaleReceipt, lines: FiscalReceiptSamples.Water);

        using var json = JsonDocument.Parse(_builder.BuildReceipt(receipt, FiscalReceiptSamples.Device()));

        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("documento_riferimento").ValueKind);
        Assert.Equal(FiscalDriverProtocols.AdeCloud, _builder.Protocol);
        Assert.True(_builder.ReportsZClosure);
    }

    [Fact]
    public void Requests_AskForTheClosureAndTheStatus()
    {
        var closure = _builder.BuildZClosure(FiscalReceiptSamples.Device(), new DateOnly(2026, 3, 2));

        Assert.Equal("{\"operazione\":\"chiusura_giornaliera\",\"data\":\"2026-03-02\"}", closure);
        Assert.Equal("{\"operazione\":\"stato_servizio\"}", _builder.BuildStatusRequest());
    }

    [Fact]
    public void ZReport_ReadsAmountsSentAsNumbersOrText()
    {
        const string Raw = /*lang=json,strict*/ """{"esito":"OK","numero_chiusura":9,"id_trasmissione":"T-1","totali":{"documenti":3,"annullamenti":"1","resi":true,"contanti":"12.50","elettronico":7.25,"totale":"abc","riepilogo_iva":[1,{"aliquota_iva":22,"natura":"","imponibile":"10.00","imposta":2.2},{"aliquota_iva":0,"natura":"N4","imponibile":5}]}}""";

        var report = _builder.ParseZReport(Raw);

        Assert.Equal((9, 3, 1, 0), (report.ZReportNumber, report.ReceiptsCount, report.VoidsCount, report.ReturnsCount));
        Assert.Equal((12.50m, 7.25m, 0m), (report.TotalCash, report.TotalElectronic, report.TotalAmount));
        Assert.Equal("T-1", report.TransmissionId);
        Assert.Equal(2, report.VatBreakdown.Count);
        Assert.Equal(new VatBreakdownRow(22m, null, null, 10m, 2.2m, 12.2m), report.VatBreakdown[0]);
        Assert.Equal(new VatBreakdownRow(0m, "N4", null, 5m, 0m, 5m), report.VatBreakdown[1]);
    }

    [Theory]
    [InlineData("""{"esito":"OK","numero_chiusura":1}""")]
    [InlineData("""{"esito":"OK","numero_chiusura":1,"totali":5}""")]
    [InlineData("""{"esito":"OK","numero_chiusura":1,"totali":{"riepilogo_iva":{}}}""")]
    [InlineData("""{"esito":"OK","numero_chiusura":1,"id_trasmissione":7,"totali":{}}""")]
    public void ZReport_DefaultsTheMissingTotals(string raw)
    {
        var report = _builder.ParseZReport(raw);

        Assert.Equal((1, 0, 0m), (report.ZReportNumber, report.ReceiptsCount, report.TotalAmount));
        Assert.Empty(report.VatBreakdown);
        Assert.Null(report.TransmissionId);
    }

    [Theory]
    [InlineData("x", "invalid_response")]
    [InlineData("[]", "invalid_response")]
    [InlineData("""{"numero_chiusura":1}""", "invalid_response")]
    [InlineData("""{"esito":"KO","messaggio":"no paper"}""", "no paper")]
    [InlineData("""{"esito":"KO","messaggio":5}""", "invalid_response")]
    [InlineData("""{"esito":"OK"}""", "invalid_response")]
    [InlineData("""{"esito":"OK","numero_chiusura":"3"}""", "invalid_response")]
    [InlineData("""{"esito":"OK","numero_chiusura":1.5}""", "invalid_response")]
    public void ZReport_ARefusalCarriesTheMessageOfTheService(string raw, string message)
    {
        var refused = Assert.Throws<FieldRuleViolationException>(() => _builder.ParseZReport(raw));

        Assert.Equal("fiscal_z_closure_refused", refused.Code);
        Assert.Equal(message, refused.Parameters["message"]);
    }

    [Theory]
    [InlineData("x")]
    [InlineData("3")]
    [InlineData("{}")]
    [InlineData("""{"esito":1}""")]
    public void ReceiptResponse_WithoutAnOutcomeIsNotUnderstood(string raw) =>
        Assert.Equal(new DeviceReceiptResult(Understood: false, Accepted: false), _builder.ParseReceiptResponse(raw));

    [Fact]
    public void ReceiptResponse_ReadsTheOutcomeAndTheNumbers()
    {
        var accepted = _builder.ParseReceiptResponse(_builder.SimulateReceiptResponse(5, 42));
        var refused = _builder.ParseReceiptResponse(/*lang=json,strict*/ """{"esito":"KO","messaggio":"duplicate"}""");

        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: true, 42, 5), accepted);
        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: false, Message: "duplicate"), refused);
    }

    [Theory]
    [InlineData("x")]
    [InlineData("""{"esito":"KO","stato":"Online"}""")]
    [InlineData("""{"esito":"OK"}""")]
    [InlineData("""{"esito":"OK","stato":"Sleeping","chiusura_richiesta":false}""")]
    public void Status_AnUnclearAnswerIsAnError(string raw)
    {
        var report = _builder.ParseStatus(raw);

        Assert.Equal(new DeviceStatusReport(FiscalDeviceStatuses.Error, null, 0, PaperOk: true, ZClosureRequired: false), report);
    }

    [Fact]
    public void Status_SimulatedAnswersRoundTrip()
    {
        var expected = new DeviceStatusReport(FiscalDeviceStatuses.ZClosureRequired, "2.0", 0, PaperOk: true, ZClosureRequired: true);

        Assert.Equal(expected, _builder.ParseStatus(_builder.SimulateStatusResponse(expected)));
    }
}
