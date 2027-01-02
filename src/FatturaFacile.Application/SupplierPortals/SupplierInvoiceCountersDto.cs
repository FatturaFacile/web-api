// <copyright file="SupplierInvoiceCountersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The invoices of the supplier by status.</summary>
/// <param name="Total">How many.</param>
/// <param name="ByProcessingStatus">By approval state.</param>
/// <param name="ByPaymentStatus">By payment state.</param>
public sealed record SupplierInvoiceCountersDto(int Total, IReadOnlyDictionary<string, int> ByProcessingStatus, IReadOnlyDictionary<string, int> ByPaymentStatus);
