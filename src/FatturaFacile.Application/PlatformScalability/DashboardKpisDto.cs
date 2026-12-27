// <copyright file="DashboardKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The figures of the tenant.</summary>
/// <param name="Contacts">The contacts.</param>
/// <param name="Products">The products.</param>
/// <param name="Invoices">The invoices.</param>
/// <param name="InvoicedLast12Months">The gross invoiced in the last twelve months.</param>
/// <param name="GeneratedAt">When computed.</param>
public sealed record DashboardKpisDto(int Contacts, int Products, int Invoices, string InvoicedLast12Months, DateTimeOffset GeneratedAt);
