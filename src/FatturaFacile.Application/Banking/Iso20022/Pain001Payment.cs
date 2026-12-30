// <copyright file="Pain001Payment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// One credit transfer of a pain.001 file.
/// </summary>
/// <param name="EndToEndId">The end-to-end identification (at most 35 characters).</param>
/// <param name="CreditorName">The name of the creditor.</param>
/// <param name="CreditorIban">The IBAN of the creditor.</param>
/// <param name="Amount">The amount, in the currency of the file.</param>
/// <param name="Remittance">The unstructured remittance information.</param>
public sealed record Pain001Payment(string EndToEndId, string CreditorName, string CreditorIban, decimal Amount, string Remittance)
{
    /// <summary>Gets the structured creditor reference (QR reference or SCOR); <see langword="null"/> writes unstructured text only.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the type of <see cref="Reference"/>, "QRR" or "SCOR".</summary>
    public string? ReferenceType { get; init; }
}
