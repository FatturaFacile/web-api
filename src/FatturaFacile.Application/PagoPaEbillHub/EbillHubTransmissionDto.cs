// <copyright file="EbillHubTransmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>A transmission of an invoice through the eBill hub.</summary>
public sealed record EbillHubTransmissionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the biller profile that sends it.</summary>
    public Guid? BillerProfileId { get; init; }

    /// <summary>Gets the name of the biller.</summary>
    public string? BillerName { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the transaction identifier of the network.</summary>
    public string? TransactionId { get; init; }

    /// <summary>Gets the account of the customer at the network; empty when the invoice does not go through the network.</summary>
    public string? EbillAccountId { get; init; }

    /// <summary>Gets the status the hub shows.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the reason code of a rejection.</summary>
    public string? RejectionReasonCode { get; init; }

    /// <summary>Gets the note of a rejection.</summary>
    public string? RejectionReasonText { get; init; }

    /// <summary>Gets the fallback channel the invoice went through.</summary>
    public string? FallbackMethod { get; init; }

    /// <summary>Gets when the fallback channel was used.</summary>
    public DateTime? FallbackExecutedAt { get; init; }

    /// <summary>Gets when the invoice reached the e-banking.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets when the debtor approved the payment.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets when the invoice was paid.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets when the transmission was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the trail; empty in a list.</summary>
    public IReadOnlyList<EbillHubEventDto>? Events { get; init; }
}
