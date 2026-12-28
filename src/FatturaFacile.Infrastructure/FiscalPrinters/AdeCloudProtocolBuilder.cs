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

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int? Number(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : null;
}
