// <copyright file="PagoPaPayloadReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.FiscalEngine.Xml;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Reads the receipts (RT) and the flows of the settlement (FdR) of PagoPA, sent as XML or as JSON. A JSON payload is turned into the
/// same tree as an XML one, so both are checked against the structural profiles of the fiscal engine and read by the same names.
/// </summary>
public static class PagoPaPayloadReader
{
    /// <summary>The format of an XML payload.</summary>
    public const string Xml = "xml";

    /// <summary>The format of a JSON payload.</summary>
    public const string Json = "json";

    private const string PaymentElement = "datiSingoliPagamenti";
    private const int DateLength = 10;
    private const decimal CentsPerEuro = 100m;
    private const string AmountCents = "cents";

    private static readonly PagoPaReceiptCheck ReceiptCheck = new();
    private static readonly PagoPaReportingFlowCheck FlowCheck = new();

    /// <summary>Reads a receipt.</summary>
    /// <param name="payload">The payload.</param>
    /// <param name="format">"xml" or "json"; guessed from the payload when <see langword="null"/>.</param>
    /// <returns>What the receipt says.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The payload is not a valid receipt.</exception>
    public static PagoPaReceiptData Receipt(string payload, string? format)
    {
        var xml = ToXml(payload, format);
        var errors = ReceiptCheck.Errors(xml);
        if (errors.Count > 0)
        {
            throw PagoPaErrors.InvalidPayload(errors);
        }

        var source = PagoPaCanonical.Load(xml)!;
        string? Read(params string[] names) => PagoPaCanonical.Text(source, names);

        return new PagoPaReceiptData(
            Read("iuv", "identificativoUnivocoVersamento")!,
            Read("ccp", "codiceContestoPagamento")!,
            Read("notice_number", "numeroAvviso"),
            Read("psp_id", "identificativoPSP", "codiceIdentificativoUnivoco"),
            Read("psp_name", "denominazioneAttestante", "ragioneSociale"),
            Read("payment_channel", "canalePagamento", "tipoVersamento"),
            Cents(PagoPaCanonical.Amount(AmountCents, "euro", Read("paid_amount_cents"), Read("importoTotalePagato", "paid_amount")))!.Value,
            Cents(PagoPaCanonical.Amount(AmountCents, "euro", Read("fee_cents"), Read("commissioniApplicatePSP", "fee"))) ?? 0,
            Instant(Read("payment_timestamp", "dataEsitoSingoloPagamento", "dataOraMessaggioRicevuta", "dataOraMessaggio")));
    }

    /// <summary>Reads a flow of the settlement.</summary>
    /// <param name="payload">The payload.</param>
    /// <param name="format">"xml" or "json"; guessed from the payload when <see langword="null"/>.</param>
    /// <returns>What the flow says.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The payload is not a valid flow.</exception>
    public static PagoPaFlowData Flow(string payload, string? format)
    {
        var xml = ToXml(payload, format);
        var errors = FlowCheck.Errors(xml);
        if (errors.Count > 0)
        {
            throw PagoPaErrors.InvalidPayload(errors);
        }

        var source = PagoPaCanonical.Load(xml)!;
        string? Read(params string[] names) => PagoPaCanonical.Text(source, names);

        var iur = Read("iur", "identificativoUnivocoRegolamento")!;
        var count = Read("total_payments_count", "numeroTotalePagamenti");
        var lines = source.DescendantsAndSelf()
            .Where(e => string.Equals(e.Name.LocalName, PaymentElement, StringComparison.Ordinal))
            .Select(entry => Line(entry, iur))
            .ToList();
        return new PagoPaFlowData(
            Read("flow_id", "identificativoFlusso")!,
            iur,
            Day(Read("flow_date", "dataOraFlusso")),
            Read("psp_id", "codiceIdentificativoUnivoco"),
            Read("psp_name", "denominazioneMittente"),
            Day(Read("regulation_date", "dataRegolamento")),
            count is null ? null : int.Parse(count, CultureInfo.InvariantCulture),
            Cents(PagoPaCanonical.Amount(AmountCents, "euro", Read("total_amount_cents"), Read("importoTotalePagamenti", "total_amount"))),
            lines);
    }

    /// <summary>Guesses the format of a payload that does not state it.</summary>
    /// <param name="payload">The payload.</param>
    /// <returns>"xml" when the payload starts with a tag, else "json".</returns>
    public static string Guess(string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return payload.TrimStart() is ['<', ..] ? Xml : Json;
    }

    private static PagoPaFlowLine Line(XElement entry, string flowIur)
    {
        string? Read(params string[] names) => PagoPaCanonical.Text(entry, names);

        return new PagoPaFlowLine(
            Read("iuv", "identificativoUnivocoVersamento")!,
            Read("iur", "identificativoUnivocoRiscossione") ?? flowIur,
            Cents(PagoPaCanonical.Amount(AmountCents, "euro", Read("paid_amount_cents"), Read("singoloImportoPagato", "paid_amount")))!.Value,
            Read("outcome_code", "codiceEsitoSingoloPagamento") ?? "0",
            Day(Read("settlement_date", "dataEsitoSingoloPagamento")));
    }

    private static long? Cents(XElement? amount) => amount switch
    {
        null => null,
        _ when string.Equals(amount.Name.LocalName, AmountCents, StringComparison.Ordinal) => long.Parse(amount.Value, CultureInfo.InvariantCulture),
        _ => (long)Math.Round(decimal.Parse(amount.Value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture) * CentsPerEuro, 0, MidpointRounding.AwayFromZero),
    };

    private static DateOnly? Day(string? text) =>
        text is { Length: >= DateLength } && DateOnly.TryParseExact(text[..DateLength], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day
            : null;

    private static DateTime? Instant(string? text) =>
        text is not null && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : null;

    private static string ToXml(string payload, string? format)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var kind = format ?? Guess(payload);
        return string.Equals(kind, Json, StringComparison.Ordinal) ? FromJson(payload) : payload;
    }

    private static string FromJson(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw PagoPaErrors.InvalidPayload(["The document is not a JSON object."]);
            }

            var root = new XElement("root");
            Fill(root, document.RootElement);
            return root.ToString(SaveOptions.DisableFormatting);
        }
        catch (JsonException)
        {
            throw PagoPaErrors.InvalidPayload(["The document is not valid JSON."]);
        }
    }

    private static void Fill(XElement parent, JsonElement value)
    {
        using var properties = value.EnumerateObject();
        foreach (var property in properties)
        {
            var name = string.Equals(property.Name, "payments", StringComparison.Ordinal) || string.Equals(property.Name, "items", StringComparison.Ordinal)
                ? PaymentElement
                : XmlConvert.EncodeLocalName(property.Name);
            if (property.Value.ValueKind == JsonValueKind.Array)
            {
                using var entries = property.Value.EnumerateArray();
                foreach (var item in entries)
                {
                    parent.Add(Node(name, item));
                }
            }
            else if (property.Value.ValueKind != JsonValueKind.Null)
            {
                parent.Add(Node(name, property.Value));
            }
        }
    }

    private static XElement Node(string name, JsonElement value)
    {
        var node = new XElement(name);
        if (value.ValueKind == JsonValueKind.Object)
        {
            Fill(node, value);
        }
        else
        {
            node.Value = value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText();
        }

        return node;
    }
}
