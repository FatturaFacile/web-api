// <copyright file="RmaFiscalAdvice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The fiscal treatment of the refund of one return: which document to issue (TD04 or Gutschrift), the link to the original document
/// (DatiFattureCollegate, MWST reference) and the Art. 26 DPR 633/72 one-year VAT variation check for Italy.
/// </summary>
/// <param name="Country">The fiscal country of the original invoice.</param>
/// <param name="DocumentType">The document to issue ("TD04", "gutschrift" or "none").</param>
/// <param name="OriginalDocumentNumber">The number of the original invoice.</param>
/// <param name="OriginalDocumentDate">The date of the original invoice.</param>
/// <param name="DaysElapsed">The days from the original invoice.</param>
/// <param name="Art26OneYearExceeded">Whether more than a year has passed.</param>
/// <param name="VatRecoverable">Whether the VAT of a commercial return can be recovered.</param>
/// <param name="Natura">The VAT nature the credit note takes when the VAT cannot be recovered.</param>
/// <param name="WarningCode">The code of the warning.</param>
/// <param name="WarningMessage">The translated warning.</param>
/// <param name="LinkedDocument">The data of the link to the original document.</param>
public sealed record RmaFiscalAdvice(
    string Country,
    string DocumentType,
    string? OriginalDocumentNumber,
    DateOnly? OriginalDocumentDate,
    int DaysElapsed,
    bool Art26OneYearExceeded,
    bool VatRecoverable,
    string? Natura,
    string? WarningCode,
    string? WarningMessage,
    IReadOnlyDictionary<string, string?> LinkedDocument)
{
    /// <summary>The document of an Italian credit note.</summary>
    public const string DocumentTd04 = "TD04";

    /// <summary>The document of a Swiss credit note.</summary>
    public const string DocumentGutschrift = "gutschrift";

    /// <summary>No document can be issued, because the return has no original invoice.</summary>
    public const string DocumentNone = "none";
}
