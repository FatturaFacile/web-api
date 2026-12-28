// <copyright file="RetailReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A return of goods with its refund split.</summary>
public sealed record RetailReturnDto
{
    /// <summary>Gets the record.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the till sale.</summary>
    public Guid PosSaleId { get; init; }

    /// <summary>Gets the session that settled it.</summary>
    public Guid PosSessionId { get; init; }

    /// <summary>Gets the return document, when the sale had a commercial document.</summary>
    public Guid? CommercialDocumentId { get; init; }

    /// <summary>Gets why the goods came back.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the refund method.</summary>
    public string RefundMethod { get; init; } = string.Empty;

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the tax total.</summary>
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Gets the cash handed back.</summary>
    public decimal CashRefunded { get; init; }

    /// <summary>Gets the value refunded otherwise.</summary>
    public decimal OtherRefunded { get; init; }

    /// <summary>Gets what went back to the gift cards the sale was paid with.</summary>
    public decimal GiftCardRefunded { get; init; }

    /// <summary>Gets the store credit code.</summary>
    public string? StoreCreditCode { get; init; }

    /// <summary>Gets when it was recorded.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the returned lines; the list of returns leaves them out.</summary>
    public IReadOnlyList<RetailReturnLineDto>? Lines { get; init; }
}
