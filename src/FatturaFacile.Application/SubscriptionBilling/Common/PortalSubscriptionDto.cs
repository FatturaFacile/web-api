// <copyright file="PortalSubscriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A subscription of the customer, as the customer portal shows it.
/// </summary>
/// <param name="Id">The subscription.</param>
/// <param name="SubscriptionNumber">The number.</param>
/// <param name="Name">The name.</param>
/// <param name="Plan">The name of the plan.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="NextBillingDate">The day the current period starts, or <see langword="null"/> once cancelled.</param>
/// <param name="TermEndDate">The last day of the committed term.</param>
/// <param name="AutoRenew">Whether the subscription renews itself.</param>
/// <param name="Invoices">The issued invoices.</param>
public sealed record PortalSubscriptionDto(
    Guid Id,
    string SubscriptionNumber,
    string? Name,
    string? Plan,
    string Status,
    string Currency,
    DateOnly? NextBillingDate,
    DateOnly? TermEndDate,
    bool AutoRenew,
    IReadOnlyList<PortalInvoiceDto> Invoices);
