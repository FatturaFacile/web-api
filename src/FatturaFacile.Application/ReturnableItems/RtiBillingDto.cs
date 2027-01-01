// <copyright file="RtiBillingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A billing with its lines.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="BillingNumber">The billing number.</param>
/// <param name="BillingType">The billing type.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="PeriodStart">The period start.</param>
/// <param name="PeriodEnd">The period end.</param>
/// <param name="Status">The status.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="TotalAmount">The total amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GeneratedInvoiceId">The generated invoice identifier.</param>
/// <param name="GeneratedInvoiceNumber">The generated invoice number.</param>
/// <param name="ApprovedAt">The approved at.</param>
/// <param name="Lines">The lines.</param>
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
    /// <param name="b">Balance or billing row.</param>
    /// <param name="lines">Lines of the document.</param>
    /// <returns>The billing.</returns>
    public static RtiBillingDto From(RtiDemurrageBilling b, IEnumerable<RtiDemurrageBillingLine> lines)
    {
        ArgumentNullException.ThrowIfNull(b);
        return new(b.Id, b.BillingNumber, b.BillingType, b.CounterpartyType, b.CounterpartyId, b.PeriodStart, b.PeriodEnd, b.Status, b.TaxRate, b.TotalAmount, b.Currency, b.GeneratedInvoiceId, b.GeneratedInvoiceNumber, b.ApprovedAt, [.. lines.Select(RtiBillingLineDto.From)]);
    }
}
