// <copyright file="PayableBatchPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What a payment batch with the given criteria would contain; nothing is saved.
/// </summary>
/// <param name="CutoffDate">The cutoff date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Candidates">The invoices the criteria select.</param>
/// <param name="CreditNotes">The open credit notes of their suppliers.</param>
/// <param name="Excluded">The due invoices left out, with the reason.</param>
/// <param name="Batch">The batch the criteria would produce.</param>
public sealed record PayableBatchPreviewDto(
    string CutoffDate,
    string Currency,
    IReadOnlyList<PayableItemDto> Candidates,
    IReadOnlyList<PayableItemDto> CreditNotes,
    IReadOnlyList<PayableExcludedDto> Excluded,
    PayableBatchDto Batch);
