// <copyright file="FeePaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>A fee payment.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FeeInstalmentId">The instalment.</param>
/// <param name="MemberId">The member.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaidOn">The payment date.</param>
/// <param name="Method">The method.</param>
/// <param name="Reference">The external reference.</param>
/// <param name="ReversedAt">When it was reversed (UTC).</param>
/// <param name="ReversalReason">Why it was reversed.</param>
/// <param name="ReversedBy">Who reversed it.</param>
/// <param name="Receipt">The receipt.</param>
public sealed record FeePaymentDto(
    Guid Id,
    Guid FeeInstalmentId,
    Guid MemberId,
    decimal Amount,
    DateOnly PaidOn,
    string Method,
    string? Reference,
    DateTime? ReversedAt,
    string? ReversalReason,
    Guid? ReversedBy,
    FeeReceiptDto? Receipt);
