// <copyright file="PayableBatchSetOffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A supplier credit note offset against the invoices of a batch.
/// </summary>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="CreditNoteNumber">The number of the credit note.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="Amount">The amount used.</param>
/// <param name="AppliedToItemIds">The invoices it was offset against.</param>
public sealed record PayableBatchSetOffDto(
    Guid CreditNoteId,
    string CreditNoteNumber,
    Guid SupplierId,
    string? SupplierName,
    [property: FixedScaleDecimal(2)] decimal Amount,
    IReadOnlyList<Guid> AppliedToItemIds);
