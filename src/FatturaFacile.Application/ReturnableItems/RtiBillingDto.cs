// <copyright file="RtiBillingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A billing with its lines.</summary>
public sealed record RtiBillingDto(
    Guid Id,
    string BillingNumber,
    string BillingType,
    string CounterpartyType,
    Guid CounterpartyId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Status,
    decimal TaxRate,
    decimal TotalAmount,
    string Currency,
    Guid? GeneratedInvoiceId,
    string? GeneratedInvoiceNumber,
    DateTime? ApprovedAt,
    IReadOnlyList<RtiBillingLineDto> Lines)
{
    /// <summary>The view of a billing.</summary>
    /// <param name="b">The b.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The result.</returns>
    public static RtiBillingDto From(RtiDemurrageBilling b, IEnumerable<RtiDemurrageBillingLine> lines)
    {
        ArgumentNullException.ThrowIfNull(b);
        return new(b.Id, b.BillingNumber, b.BillingType, b.CounterpartyType, b.CounterpartyId, b.PeriodStart, b.PeriodEnd, b.Status, b.TaxRate, b.TotalAmount, b.Currency, b.GeneratedInvoiceId, b.GeneratedInvoiceNumber, b.ApprovedAt, [.. lines.Select(RtiBillingLineDto.From)]);
    }
}
