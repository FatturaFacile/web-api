// <copyright file="DonationReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>A donation receipt.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="DonationId">The donation.</param>
/// <param name="Number">The printed number.</param>
/// <param name="FiscalYear">The year of the numbering.</param>
/// <param name="SequentialNumber">The position in the year.</param>
/// <param name="IssuedOn">The issue date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Holder">The snapshot at issue.</param>
/// <param name="CancelledAt">When it was cancelled (UTC).</param>
/// <param name="CancellationReason">Why it was cancelled.</param>
public sealed record DonationReceiptDto(
    Guid Id,
    Guid DonationId,
    string Number,
    int FiscalYear,
    int SequentialNumber,
    DateOnly IssuedOn,
    decimal Amount,
    DonationReceiptHolder Holder,
    DateTime? CancelledAt,
    string? CancellationReason);
