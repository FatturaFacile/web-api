// <copyright file="CreditNoteCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// The fiscal check of the credit note of a customer return (Laravel "CreditNoteFiscalControlService::check").
/// </summary>
/// <param name="CustomerReturnId">The customer return.</param>
/// <param name="RmaNumber">The return number.</param>
/// <param name="Jurisdiction">The jurisdiction of the original invoice.</param>
/// <param name="OriginalInvoiceId">The original invoice.</param>
/// <param name="OriginalInvoiceNumber">The number of the original invoice.</param>
/// <param name="OriginalInvoiceDate">The date of the original invoice.</param>
/// <param name="CreditNoteDate">The date of the credit note.</param>
/// <param name="DaysElapsed">The days since the original invoice.</param>
/// <param name="Art26OneYearExceeded">Whether more than a year passed (Art. 26 DPR 633/72).</param>
/// <param name="IsCommercialAgreement">Whether the return is a commercial agreement rather than a defect.</param>
/// <param name="VatRecoverable">Whether the VAT can be recovered.</param>
/// <param name="ProposedDocumentType">The document type proposed ("TD04" in Italy).</param>
/// <param name="ProposedNatura">The VAT nature proposed ("N2.2" past the year).</param>
/// <param name="ProposedTaxRate">The tax rate proposed with the nature.</param>
/// <param name="WarningCode">The code of the fiscal warning.</param>
/// <param name="WarningMessage">The translated fiscal warning.</param>
/// <param name="DatiFattureCollegate">The linked invoice for the e-invoice.</param>
/// <param name="Totals">The totals of the credit note, after the restocking fee.</param>
/// <param name="ProposedLines">The lines of the credit note.</param>
public sealed record CreditNoteCheckDto(
    Guid CustomerReturnId,
    string RmaNumber,
    string Jurisdiction,
    Guid OriginalInvoiceId,
    string OriginalInvoiceNumber,
    DateOnly OriginalInvoiceDate,
    DateOnly CreditNoteDate,
    int DaysElapsed,
    bool Art26OneYearExceeded,
    bool IsCommercialAgreement,
    bool VatRecoverable,
    string ProposedDocumentType,
    string? ProposedNatura,
    decimal? ProposedTaxRate,
    string? WarningCode,
    string? WarningMessage,
    CreditNoteLinkedDocumentDto DatiFattureCollegate,
    CreditNoteTotalsDto Totals,
    IReadOnlyList<CreditNoteProposedLineDto> ProposedLines);
