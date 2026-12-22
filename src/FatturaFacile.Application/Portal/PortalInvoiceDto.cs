// <copyright file="PortalInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal invoice representation (Laravel "PortalInvoiceResource").
/// </summary>
/// <param name="Id">The invoice identifier.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="Date">The document date.</param>
/// <param name="DueDate">The due date, if any.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="TotalPaid">The amount paid so far.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="IsPaid">Whether the invoice is fully paid.</param>
/// <param name="Notes">The invoice notes.</param>
/// <param name="Items">The invoice lines, when loaded.</param>
public sealed record PortalInvoiceDto(
    Guid Id,
    string InvoiceNumber,
    DateOnly Date,
    DateOnly? DueDate,
    string Currency,
    decimal TotalNet,
    decimal TotalTax,
    decimal TotalGross,
    decimal TotalPaid,
    string PaymentStatus,
    bool IsPaid,
    string? Notes,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PortalInvoiceItemDto>? Items = null);
