// <copyright file="SwissUidValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A valid Swiss enterprise identification number.</summary>
/// <param name="Number">The number as CHE-123.456.789.</param>
/// <param name="VatSuffix">The VAT register suffix, or <see langword="null"/>.</param>
/// <param name="Digits">The nine digits.</param>
public sealed record SwissUidValue(string Number, string? VatSuffix, string Digits)
{
    /// <summary>Gets the number with its VAT suffix.</summary>
    public string WithSuffix => VatSuffix is null ? Number : Number + " " + VatSuffix;
}
