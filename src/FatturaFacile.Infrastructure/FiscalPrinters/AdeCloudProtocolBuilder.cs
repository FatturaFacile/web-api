// <copyright file="AdeCloudProtocolBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>The JSON of the AdE cloud commercial document.</summary>
public sealed class AdeCloudProtocolBuilder : IFiscalProtocolBuilder
{
    private static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <inheritdoc/>
    public string Protocol => FiscalDriverProtocols.AdeCloud;

    /// <inheritdoc/>
    public bool ReportsZClosure => true;

    /// <inheritdoc/>
    public string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var type = receipt.Draft.DocumentType switch
        {
            FiscalDocumentTypes.VoidReceipt => "ANNULLAMENTO",
            FiscalDocumentTypes.ReturnReceipt => "RESO",
            _ => "VENDITA",
        };
        var original = receipt.Draft.Original;
        return JsonSerializer.Serialize(
            new
            {
                tipo_documento = type,
                documento_riferimento = original is null
                    ? null
                    : new
                    {
                        matricola_rt = original.MatricolaRt,
                        data = original.EmissionDate,
                        numero_chiusura = original.ZClosureNumber,
                        numero_documento = original.ReceiptNumber,
                    },
                righe = receipt.Draft.Lines.Select(l => new
                {
                    descrizione = l.Description,
                    quantita = l.Quantity,
                    prezzo_unitario = l.UnitPrice,
                    aliquota_iva = l.TaxRate,
                    natura = l.VatNature,
                    importo_lordo = l.Gross(),
                }),
                riepilogo_iva = receipt.VatBreakdown.Select(r => new { aliquota_iva = r.Rate, natura = r.Nature, imponibile = r.Net, imposta = r.Vat }),
                pagamenti = new { contanti = receipt.CashAmount, elettronico = receipt.ElectronicAmount },
                totale = receipt.TotalAmount,
                lotteria = receipt.LotteryCode,
                codice_fiscale_cliente = receipt.CustomerTaxId,
            },
            Json);
    }

    /// <inheritdoc/>
    public string BuildZClosure(FiscalPrinterDevice device, DateOnly date) =>
        JsonSerializer.Serialize(new { operazione = "chiusura_giornaliera", data = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) }, Json);

    /// <inheritdoc/>
    public ZReportTotals ParseZReport(string raw)
    {
        using var document = Decode(raw);
        if (document is null || !string.Equals(Text(document.RootElement, "esito"), "OK", StringComparison.Ordinal)
            || Number(document.RootElement, "numero_chiusura") is not { } number)
        {
            var message = document is null ? null : Text(document.RootElement, "messaggio");
            throw FiscalRule.Broken("fiscal_device_id", "z_closure_refused", "The device refused the Z closure.", ("message", message ?? "invalid_response"));
        }

        var totals = document.RootElement.TryGetProperty("totali", out var found) && found.ValueKind == JsonValueKind.Object ? found : default;
        List<VatBreakdownRow> rows = [];
        if (totals.ValueKind == JsonValueKind.Object && totals.TryGetProperty("riepilogo_iva", out var list) && list.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < list.GetArrayLength(); index++)
            {
                var row = list[index];
                if (row.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                var net = Amount(row, "imponibile");
                var vat = Amount(row, "imposta");
                rows.Add(new VatBreakdownRow(Amount(row, "aliquota_iva"), Text(row, "natura") is { Length: > 0 } nature ? nature : null, Department: null, net, vat, net + vat));
            }
        }

        return new ZReportTotals(
            number,
            (int)Amount(totals, "documenti"),
            (int)Amount(totals, "annullamenti"),
            (int)Amount(totals, "resi"),
            Amount(totals, "contanti"),
            Amount(totals, "elettronico"),
            Amount(totals, "totale"),
            rows,
            Text(document.RootElement, "id_trasmissione"));
    }

    /// <inheritdoc/>
    public string BuildStatusRequest() => JsonSerializer.Serialize(new { operazione = "stato_servizio" }, Json);

    /// <inheritdoc/>
    public DeviceReceiptResult ParseReceiptResponse(string raw)
    {
        using var document = Decode(raw);
        return document is null || Text(document.RootElement, "esito") is not { } outcome
            ? new DeviceReceiptResult(Understood: false, Accepted: false)
            : new DeviceReceiptResult(
                Understood: true,
                Accepted: string.Equals(outcome, "OK", StringComparison.Ordinal),
                Number(document.RootElement, "progressivo"),
                Number(document.RootElement, "numero_chiusura"),
                Text(document.RootElement, "messaggio"));
    }

    /// <inheritdoc/>
    public DeviceStatusReport ParseStatus(string raw)
    {
        using var document = Decode(raw);
        if (document is null || !string.Equals(Text(document.RootElement, "esito"), "OK", StringComparison.Ordinal))
        {
            return new DeviceStatusReport(FiscalDeviceStatuses.Error, FirmwareVersion: null, 0, PaperOk: true, ZClosureRequired: false);
        }

        var root = document.RootElement;
        var state = Text(root, "stato");
        return new DeviceStatusReport(
            state is not null && FiscalDeviceStatuses.All.Contains(state, StringComparer.Ordinal) ? state : FiscalDeviceStatuses.Error,
            Text(root, "versione"),
            0,
            PaperOk: true,
            root.TryGetProperty("chiusura_richiesta", out var due) && due.ValueKind == JsonValueKind.True);
    }

    /// <inheritdoc/>
    public string SimulateReceiptResponse(int zClosureNumber, int progressiveNumber) =>
        JsonSerializer.Serialize(
            new
            {
                esito = "OK",
                progressivo = progressiveNumber,
                numero_chiusura = zClosureNumber,
                id_documento = string.Create(CultureInfo.InvariantCulture, $"SIM-{zClosureNumber}-{progressiveNumber}"),
            },
            Json);

    /// <inheritdoc/>
    public string SimulateStatusResponse(DeviceStatusReport status)
    {
        ArgumentNullException.ThrowIfNull(status);
        return JsonSerializer.Serialize(new { esito = "OK", stato = status.Status, versione = status.FirmwareVersion, chiusura_richiesta = status.ZClosureRequired }, Json);
    }

    private static JsonDocument? Decode(string raw)
    {
        try
        {
            var document = JsonDocument.Parse(raw);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                return document;
            }

            document.Dispose();
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static decimal Amount(JsonElement root, string name)
    {
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(name, out var value))
        {
            return 0m;
        }

        // The service sends amounts as numbers or as text.
        var text = value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();
        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : 0m;
    }

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int? Number(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : null;
}
