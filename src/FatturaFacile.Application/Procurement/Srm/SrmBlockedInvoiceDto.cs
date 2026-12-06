// <copyright file="SrmBlockedInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// A supplier invoice that the matching blocked.
/// </summary>
/// <param name="RunId">The matching run.</param>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="PurchaseOrderId">The order it was matched against.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="Status">The matching status.</param>
/// <param name="Currency">The currency of the run.</param>
/// <param name="VarianceAmount">The variance, with two decimals.</param>
/// <param name="BlockedAt">The moment the invoice was blocked.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SrmBlockedInvoiceDto(
    Guid RunId,
    Guid PassiveInvoiceId,
    Guid? PurchaseOrderId,
    string? InvoiceNumber,
    string? SupplierName,
    string Status,
    string? Currency,
    string VarianceAmount,
    DateTime? BlockedAt);
