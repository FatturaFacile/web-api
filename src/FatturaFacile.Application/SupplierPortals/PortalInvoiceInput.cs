// <copyright file="PortalInvoiceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An invoice the supplier uploads.</summary>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="TotalNet">The net amount.</param>
/// <param name="TotalTax">The tax.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="AsnId">The shipping notice.</param>
/// <param name="Notes">Notes.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The PDF or XML file.</param>
public sealed record PortalInvoiceInput(string? InvoiceNumber, DateOnly? Date, DateOnly? DueDate, decimal? TotalNet, decimal? TotalTax, decimal TotalAmount, string? Currency, Guid? PurchaseOrderId, Guid? AsnId, string? Notes, string? FileName, ReadOnlyMemory<byte> Content);
