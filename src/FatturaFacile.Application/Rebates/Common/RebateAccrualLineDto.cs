// <copyright file="RebateAccrualLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A supplier invoice attributed to an accrual run (Laravel "AccrualRunResource" line).
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="DocumentType">The document type of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="NetAmount">The signed net amount.</param>
public sealed record RebateAccrualLineDto(
    Guid? PassiveInvoiceId,
    string? InvoiceNumber,
    string? DocumentType,
    DateOnly? InvoiceDate,
    decimal NetAmount);
