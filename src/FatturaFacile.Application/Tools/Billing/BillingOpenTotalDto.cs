// <copyright file="BillingOpenTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The money still awaited in one currency: invoices to be paid, or quotes to be answered.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Total">The sum of the issued documents.</param>
public sealed record BillingOpenTotalDto(string Currency, decimal Total);
