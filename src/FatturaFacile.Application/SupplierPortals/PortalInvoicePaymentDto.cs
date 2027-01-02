// <copyright file="PortalInvoicePaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A payment of an invoice.</summary>
/// <param name="ValueDate">The value date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentReference">The reference.</param>
public sealed record PortalInvoicePaymentDto(DateOnly ValueDate, string Amount, string Currency, string? PaymentReference);
