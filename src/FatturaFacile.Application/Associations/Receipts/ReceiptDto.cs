// <copyright file="ReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>A numbered fee receipt; the frozen holder data stays on the printed receipt only.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The number.</param>
/// <param name="FiscalYear">The year of the series.</param>
/// <param name="SequentialNumber">The sequence inside the year.</param>
/// <param name="Kind">Simple or full.</param>
/// <param name="MemberId">The person.</param>
/// <param name="IssuedOn">The issue date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Description">The description.</param>
/// <param name="CancelledAt">When it was cancelled.</param>
/// <param name="CancellationReason">Why it was cancelled.</param>
public sealed record ReceiptDto(
    Guid Id,
    string Number,
    int FiscalYear,
    int SequentialNumber,
    string Kind,
    Guid MemberId,
    DateOnly IssuedOn,
    decimal Amount,
    string Description,
    DateTime? CancelledAt,
    string? CancellationReason);
