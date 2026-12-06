// <copyright file="AllocationLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// One allocation of the allocate request, as read from the body (every field may be missing before validation).
/// </summary>
/// <param name="ReceivableItemId">The receivable item.</param>
/// <param name="Type">The allocation type.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Notes">The notes.</param>
public sealed record AllocationLineInput(
    Guid? ReceivableItemId,
    string? Type,
    decimal? Amount,
    DateOnly? ValueDate,
    Guid? SourceId,
    string? Reference,
    string? Notes);
