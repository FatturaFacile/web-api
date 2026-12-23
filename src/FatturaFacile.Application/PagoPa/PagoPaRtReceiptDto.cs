// <copyright file="PagoPaRtReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A telematic receipt (RT).</summary>
public sealed record PagoPaRtReceiptDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the debt position that was paid.</summary>
    public Guid? DebtPositionId { get; init; }

    /// <summary>Gets the unique payment identifier.</summary>
    public string Iuv { get; init; } = string.Empty;

    /// <summary>Gets the number of the payment notice.</summary>
    public string? NoticeNumber { get; init; }

    /// <summary>Gets the payment context code.</summary>
    public string Ccp { get; init; } = string.Empty;

    /// <summary>Gets the payment service provider.</summary>
    public string? PspId { get; init; }

    /// <summary>Gets the name of the payment service provider.</summary>
    public string? PspName { get; init; }

    /// <summary>Gets the channel the debtor paid through.</summary>
    public string? PaymentChannel { get; init; }

    /// <summary>Gets what was paid, in cents.</summary>
    public long PaidAmountCents { get; init; }

    /// <summary>Gets the fee of the payment service provider, in cents.</summary>
    public long FeeCents { get; init; }

    /// <summary>Gets when the debtor paid.</summary>
    public DateTime PaymentTimestamp { get; init; }

    /// <summary>Gets the entry of the books the payment was recorded in.</summary>
    public Guid? LedgerEntryId { get; init; }

    /// <summary>Gets where the receipt stands.</summary>
    public string ReconciliationStatus { get; init; } = string.Empty;
}
