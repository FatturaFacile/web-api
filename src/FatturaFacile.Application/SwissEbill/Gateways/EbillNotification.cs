// <copyright file="EbillNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// One status notification of the gateway, with the same shape for a webhook body and a status request.
/// </summary>
/// <param name="EventId">The identifier of the notification.</param>
/// <param name="Type">The type, one of the notification types.</param>
/// <param name="TransactionId">The transaction identifier.</param>
/// <param name="OccurredAt">When it happened, in UTC.</param>
public sealed record EbillNotification(string EventId, string Type, string TransactionId, DateTime OccurredAt)
{
    /// <summary>Gets the payment date chosen by the debtor.</summary>
    public DateOnly? ScheduledPaymentDate { get; init; }

    /// <summary>Gets the reason code of a rejection.</summary>
    public string? RejectionCode { get; init; }

    /// <summary>Gets the note of the debtor.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the code of a technical failure.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the text of a technical failure.</summary>
    public string? ErrorDetails { get; init; }

    /// <summary>Gets the reference of a settlement.</summary>
    public string? SettlementReference { get; init; }
}
