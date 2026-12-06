// <copyright file="ReceivableAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An allocation of an open item (Laravel "ReceivableAllocationResource").
/// </summary>
/// <param name="Id">The allocation identifier.</param>
/// <param name="ReceivableItemId">The settled item.</param>
/// <param name="SourceType">The kind of settlement.</param>
/// <param name="Origin">"manual" or "sync".</param>
/// <param name="SourceId">The source document.</param>
/// <param name="SourceReference">The reference.</param>
/// <param name="Amount">The amount; negative for a debit adjustment.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="AllocatedBy">The user who allocated.</param>
/// <param name="ReversedAt">When it was reversed.</param>
public sealed record ReceivableAllocationDto(
    Guid Id,
    Guid ReceivableItemId,
    string SourceType,
    string Origin,
    Guid? SourceId,
    string? SourceReference,
    [property: FixedScaleDecimal(2)] decimal Amount,
    DateOnly ValueDate,
    string? Notes,
    Guid? AllocatedBy,
    DateTime? ReversedAt);
