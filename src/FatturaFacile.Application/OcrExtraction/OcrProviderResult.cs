// <copyright file="OcrProviderResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>What an engine made of a file.</summary>
/// <param name="Engine">The name of the engine that read the file.</param>
/// <param name="Text">The recognised text.</param>
/// <param name="Fields">The fields found, by name: invoice_number, document_date, due_date, currency, qr_reference, total_amount, net_amount, vat_amount, vat_number and iban.</param>
/// <param name="Confidence">The confidence of the reading, from 0 to 100.</param>
/// <param name="PageCount">The number of pages that were read.</param>
/// <param name="TokensUsed">The language model tokens the engine used.</param>
/// <param name="FailureReason">Why the engine failed, or <see langword="null"/> when it read the file.</param>
public sealed record OcrProviderResult(
    string Engine,
    string? Text,
    IReadOnlyDictionary<string, string> Fields,
    decimal Confidence,
    int PageCount,
    int TokensUsed,
    string? FailureReason)
{
    /// <summary>Creates the result of an engine that could not read a file.</summary>
    /// <param name="engine">The name of the engine.</param>
    /// <param name="reason">Why.</param>
    /// <returns>The result.</returns>
    public static OcrProviderResult Failed(string engine, string reason) =>
        new(engine, Text: null, new Dictionary<string, string>(StringComparer.Ordinal), Confidence: 0m, PageCount: 0, TokensUsed: 0, reason);
}
