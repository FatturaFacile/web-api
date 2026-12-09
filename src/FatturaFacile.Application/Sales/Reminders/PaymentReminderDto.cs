// <copyright file="PaymentReminderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// A payment reminder.
/// </summary>
/// <param name="Id">The reminder.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Level">The escalation level.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The address.</param>
/// <param name="AmountDue">The outstanding amount.</param>
/// <param name="DunningFee">The dunning fee.</param>
/// <param name="InterestRatePercent">The default interest rate.</param>
/// <param name="InterestAmount">The default interest.</param>
/// <param name="TotalClaimedAmount">The amount claimed.</param>
/// <param name="QrBillAttached">Whether a QR-bill goes with it.</param>
/// <param name="QrReference">The reference of that QR-bill.</param>
/// <param name="Status">The delivery status.</param>
/// <param name="Error">Why the delivery failed.</param>
/// <param name="SentAt">When it was delivered.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last change.</param>
public sealed record PaymentReminderDto(
    Guid Id,
    Guid? TenantId,
    Guid InvoiceId,
    int Level,
    string Channel,
    string Recipient,
    [property: FixedScaleDecimal(2)] decimal AmountDue,
    [property: FixedScaleDecimal(2)] decimal DunningFee,
    [property: FixedScaleDecimal(2)] decimal InterestRatePercent,
    [property: FixedScaleDecimal(2)] decimal InterestAmount,
    [property: FixedScaleDecimal(2)] decimal TotalClaimedAmount,
    bool QrBillAttached,
    string? QrReference,
    string Status,
    string? Error,
    DateTime? SentAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
