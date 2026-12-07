// <copyright file="SwissVatReturnJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Writes and reads the JSON documents a Swiss VAT return stores (the form and its boxes, the quadratura report, the
/// reconciliation lines, the validation errors of an export) and rebuilds the calculation result of the XML builders from a stored
/// return. Names are snake_case and amounts are decimal strings, like the rest of the API.
/// </summary>
public static class SwissVatReturnJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Parses a stored document.
    /// </summary>
    /// <param name="json">The stored text, or <see langword="null"/>.</param>
    /// <param name="fallback">The document to show when nothing is stored.</param>
    /// <returns>A detached element.</returns>
    public static JsonElement Document(string? json, string fallback)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? fallback : json);
        return document.RootElement.Clone();
    }

    /// <summary>
    /// Writes the form and the boxes of a calculation.
    /// </summary>
    /// <param name="result">The calculation result.</param>
    /// <param name="form">The form: the accounting method of the return.</param>
    /// <returns>The JSON document.</returns>
    public static string AfcBoxes(SwissVatCalculationResult result, string form)
    {
        ArgumentNullException.ThrowIfNull(result);
        var boxes = result.Boxes.Select(static b => new
        {
            b.Code,
            b.Section,
            Amount = Two(b.Amount),
            BaseAmount = b.BaseAmount is { } baseAmount ? Two(baseAmount) : null,
            RatePercent = b.RatePercent is { } rate ? Two(rate) : null,
            TaxAmount = b.TaxAmount is { } tax ? Two(tax) : null,
            b.EpochBoxAlias,
        });
        return JsonSerializer.Serialize(new { Form = form, Boxes = boxes }, Options);
    }

    /// <summary>
    /// Reads the boxes of a stored form.
    /// </summary>
    /// <param name="json">The stored document.</param>
    /// <returns>The boxes; none when the document has no "boxes" array.</returns>
    public static IReadOnlyList<AfcBoxEntry> ReadBoxes(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("boxes", out var boxes) || boxes.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        List<AfcBoxEntry> result = [];
        using var enumerator = boxes.EnumerateArray();
        while (enumerator.MoveNext())
        {
            var b = enumerator.Current;
            result.Add(new AfcBoxEntry(
                b.GetProperty("code").GetString()!,
                b.GetProperty("section").GetString()!,
                Amount(b, "amount") ?? 0m,
                Amount(b, "base_amount"),
                Amount(b, "rate_percent"),
                Amount(b, "tax_amount"),
                b.TryGetProperty("epoch_box_alias", out var alias) && alias.ValueKind == JsonValueKind.String ? alias.GetString() : null));
        }

        return result;
    }

    /// <summary>
    /// Writes a quadratura report.
    /// </summary>
    /// <param name="report">The report.</param>
    /// <returns>The JSON document.</returns>
    public static string Quadratura(QuadraturaReportDto report) => JsonSerializer.Serialize(report, Options);

    /// <summary>
    /// Writes a list of values (reconciliation lines or validation errors).
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">The values.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize<T>(IReadOnlyList<T> values) => JsonSerializer.Serialize(values, Options);

    /// <summary>
    /// Rebuilds the calculation result of a stored return, for the XML builder and the quadratura validator.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <returns>The result.</returns>
    public static SwissVatCalculationResult ToResult(SwissVatReturn swissReturn)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        return new SwissVatCalculationResult(
            swissReturn.PeriodFrom,
            swissReturn.PeriodTo,
            string.Equals(swissReturn.AccountingMethod, SwissVatVocabulary.AccountingSaldosteuersatz, StringComparison.Ordinal) ? SwissVatMethod.Saldosteuersatz : SwissVatMethod.Effective,
            string.Equals(swissReturn.ConsiderationBasis, SwissVatVocabulary.ConsiderationReceived, StringComparison.Ordinal) ? SwissVatConsiderationBasis.Received : SwissVatConsiderationBasis.Agreed,
            ReadBoxes(swissReturn.AfcBoxesJson),
            swissReturn.Box200TotalTurnover,
            swissReturn.Box289TotalDeductions,
            swissReturn.Box299TaxableTurnover,
            swissReturn.Box399TotalOutputTax,
            swissReturn.Box479TotalInputTax,
            swissReturn.Box500PayableAmount,
            swissReturn.Box510CreditAmount,
            swissReturn.GrossTurnover,
            swissReturn.InvoicedVatTotal,
            swissReturn.ForfeitedInputVat,
            swissReturn.SssRevenueAdjustment,
            swissReturn.BezugsteuerBase,
            swissReturn.BezugsteuerTax);
    }

    private static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static decimal? Amount(JsonElement box, string name) =>
        box.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? decimal.Parse(value.GetString()!, CultureInfo.InvariantCulture)
            : null;
}
