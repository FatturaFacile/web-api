// <copyright file="CreditNoteApplicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// The result of applying a credit note to an invoice.
/// </summary>
/// <param name="ApplicationId">The identifier of the application.</param>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="TargetInvoiceId">The invoice the credit was applied to.</param>
/// <param name="AppliedAmount">The applied amount.</param>
/// <param name="TargetInvoiceStatus">The payment status of the invoice after the application.</param>
public sealed record CreditNoteApplicationDto(
    Guid ApplicationId,
    Guid CreditNoteId,
    Guid TargetInvoiceId,
    [property: FixedScaleDecimal(2)] decimal AppliedAmount,
    string TargetInvoiceStatus);
