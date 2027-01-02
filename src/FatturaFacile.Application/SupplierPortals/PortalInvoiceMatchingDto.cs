// <copyright file="PortalInvoiceMatchingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The read-only three-way match of an invoice.</summary>
/// <param name="Status">The result.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="EvaluatedAt">When it was matched.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Lines">The lines.</param>
public sealed record PortalInvoiceMatchingDto(string? Status, Guid PurchaseOrderId, DateTime? EvaluatedAt, PortalInvoiceMatchTotalsDto? Totals, IReadOnlyList<PortalInvoiceMatchLineDto> Lines);
