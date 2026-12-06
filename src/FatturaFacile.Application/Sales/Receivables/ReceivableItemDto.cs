// <copyright file="ReceivableItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An open item of the receivables (Laravel "ReceivableItemResource").
/// </summary>
/// <param name="Id">The item identifier.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Sequence">The installment number.</param>
/// <param name="DocumentType">"invoice" or "debit_note".</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OriginalAmount">The original amount.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="SettledAmount">The settled amount.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="ValueDate">The latest value date.</param>
/// <param name="Status">The status, "overdue" for a late open item.</param>
/// <param name="StoredStatus">The stored status.</param>
/// <param name="DaysPastDue">The days past the due date.</param>
/// <param name="DisputeReason">The reason of the dispute.</param>
/// <param name="Allocations">The allocations, when loaded.</param>
public sealed record ReceivableItemDto(
    Guid Id,
    Guid CustomerId,
    Guid? InvoiceId,
    int Sequence,
    string DocumentType,
    string? DocumentNumber,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal OriginalAmount,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    [property: FixedScaleDecimal(2)] decimal SettledAmount,
    DateOnly IssueDate,
    DateOnly DueDate,
    DateOnly? ValueDate,
    string Status,
    string StoredStatus,
    int DaysPastDue,
    string? DisputeReason,
    IReadOnlyList<ReceivableAllocationDto>? Allocations);
