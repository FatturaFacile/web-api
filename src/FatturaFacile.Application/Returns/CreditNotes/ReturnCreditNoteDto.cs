// <copyright file="ReturnCreditNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// The credit note issued for a customer return.
/// </summary>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="InvoiceNumber">The number of the credit note.</param>
/// <param name="DocumentType">The document type ("TD04" in Italy).</param>
/// <param name="VatNature">The VAT nature stated.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="CustomerReturnId">The customer return.</param>
public sealed record ReturnCreditNoteDto(Guid CreditNoteId, string InvoiceNumber, string? DocumentType, string? VatNature, decimal TotalNet, decimal TotalTax, decimal TotalGross, Guid CustomerReturnId);
