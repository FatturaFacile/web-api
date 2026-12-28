// <copyright file="RetailTicketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A sales ticket of the till.</summary>
public sealed record RetailTicketDto
{
    /// <summary>Gets the sale.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the session.</summary>
    public Guid PosSessionId { get; init; }

    /// <summary>Gets the key the till gave the sale.</summary>
    public Guid ClientUuid { get; init; }

    /// <summary>Gets the receipt number.</summary>
    public string? ReceiptNumber { get; init; }

    /// <summary>Gets the receipt number printed offline.</summary>
    public string? OfflineReceiptNumber { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the buyer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Gets the kind of payment: cash, card or mixed.</summary>
    public string PaymentMethod { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<RetailTicketItemViewDto> Items { get; init; } = [];

    /// <summary>Gets the payments.</summary>
    public IReadOnlyList<RetailTicketPaymentDto> Payments { get; init; } = [];

    /// <summary>Gets the promotions applied.</summary>
    public IReadOnlyList<RetailTicketPromotionDto> Promotions { get; init; } = [];

    /// <summary>Gets when the sale was made.</summary>
    public DateTime? CreatedAt { get; init; }
}
