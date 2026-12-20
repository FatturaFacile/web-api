// <copyright file="ClassificationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The fiscal attributes the classification starts from.</summary>
/// <param name="SupplierCountryCode">The country of the supplier.</param>
/// <param name="TransactionNature">The nature of the transaction.</param>
public sealed record ClassificationInput(string SupplierCountryCode, string TransactionNature)
{
    /// <summary>Gets the VAT nature of the supplier invoice.</summary>
    public string? SourceVatNature { get; init; }

    /// <summary>Gets a value indicating whether a customs bill covers the import.</summary>
    public bool HasCustomsImportBill { get; init; }

    /// <summary>Gets a value indicating whether the San Marino supplier charged Italian VAT.</summary>
    public bool SupplierChargedItalianVat { get; init; }

    /// <summary>Gets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; init; }

    /// <summary>Gets the type chosen by the user instead of the suggested one.</summary>
    public string? OverrideType { get; init; }
}
