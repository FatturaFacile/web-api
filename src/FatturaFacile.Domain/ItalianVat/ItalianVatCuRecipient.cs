// <copyright file="ItalianVatCuRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The identity of the recipient of a certification.
/// </summary>
/// <param name="Name">The company name, or last and first name.</param>
/// <param name="TaxCode">The codice fiscale.</param>
/// <param name="VatNumber">The VAT number without the country prefix.</param>
/// <param name="Kind">"natural" for a 16 character tax code, "legal" otherwise.</param>
public sealed record ItalianVatCuRecipient(string Name, string? TaxCode, string? VatNumber, string Kind)
{
    /// <summary>The kind of a natural person.</summary>
    public const string Natural = "natural";

    /// <summary>The kind of a legal person.</summary>
    public const string Legal = "legal";
}
