// <copyright file="RetailSaleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A sale of the retail till.</summary>
public record RetailSaleInput
{
    /// <summary>Gets the key the till gave the sale: sending it again returns the sale already registered.</summary>
    public Guid? ClientUuid { get; init; }

    /// <summary>Gets the session of the till.</summary>
    public Guid? PosSessionId { get; init; }

    /// <summary>Gets the buyer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the receipt number printed offline.</summary>
    public string? OfflineReceiptNumber { get; init; }

    /// <summary>Gets when the sale was made offline.</summary>
    public DateTimeOffset? OfflineCreatedAt { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<RetailTicketItemInput>? Items { get; init; }

    /// <summary>Gets the payments.</summary>
    public IReadOnlyList<RetailTicketPaymentInput>? Payments { get; init; }
}
