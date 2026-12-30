// <copyright file="ChildcareFamilyInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A childcare invoice addressed to the guardian.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalGross">The total with tax, as a decimal string.</param>
/// <param name="PaymentStatus">The payment status.</param>
public sealed record ChildcareFamilyInvoiceDto(Guid Id, string InvoiceNumber, DateOnly Date, string Currency, string TotalGross, string PaymentStatus);
