// <copyright file="PortalInvoiceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An invoice of the supplier.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Date">The date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="TotalPaid">What was paid.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ProcessingStatus">The approval state as the supplier sees it.</param>
/// <param name="PaymentStatus">The payment state.</param>
public sealed record PortalInvoiceRowDto(Guid Id, string InvoiceNumber, string DocumentType, DateOnly Date, DateOnly? DueDate, string TotalAmount, string TotalPaid, string Currency, string ProcessingStatus, string PaymentStatus);
