// <copyright file="PortalInvoiceDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An invoice with its way to payment.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="TotalPaid">What was paid.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ProcessingStatus">The approval state.</param>
/// <param name="PaymentStatus">The payment state.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="AsnId">The shipping notice.</param>
/// <param name="Timeline">The steps.</param>
/// <param name="Payments">The payments.</param>
/// <param name="Matching">The three-way match, for an invoice tied to an order.</param>
public sealed record PortalInvoiceDetailDto(Guid Id, string InvoiceNumber, DateOnly Date, DateOnly? DueDate, string TotalAmount, string TotalPaid, string Currency, string ProcessingStatus, string PaymentStatus, Guid? PurchaseOrderId, Guid? AsnId, IReadOnlyList<PortalInvoiceStepDto> Timeline, IReadOnlyList<PortalInvoicePaymentDto> Payments, PortalInvoiceMatchingDto? Matching);
