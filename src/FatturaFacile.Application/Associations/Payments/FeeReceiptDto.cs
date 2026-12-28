// <copyright file="FeeReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>The receipt of a fee payment.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The number.</param>
/// <param name="IssuedOn">The date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="CancelledAt">When it was cancelled (UTC).</param>
/// <param name="CancellationReason">Why it was cancelled.</param>
public sealed record FeeReceiptDto(
    Guid Id,
    string Number,
    DateOnly IssuedOn,
    decimal Amount,
    DateTime? CancelledAt,
    string? CancellationReason);
