// <copyright file="PortalInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// An issued invoice of a subscription, as the customer portal shows it.
/// </summary>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="PaymentStatus">The payment status.</param>
public sealed record PortalInvoiceDto(string InvoiceNumber, DateOnly Date, decimal TotalGross, string PaymentStatus);
