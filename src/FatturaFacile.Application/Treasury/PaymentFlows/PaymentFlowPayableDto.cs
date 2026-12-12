// <copyright file="PaymentFlowPayableDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>An open supplier invoice that can enter a credit transfer batch.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OpenAmount">What is still owed.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Iban">The IBAN to pay on, if known.</param>
public sealed record PaymentFlowPayableDto(
    Guid InvoiceId,
    string InvoiceNumber,
    Guid SupplierId,
    string SupplierName,
    DateOnly? DueDate,
    decimal OpenAmount,
    string Currency,
    string? Iban);
