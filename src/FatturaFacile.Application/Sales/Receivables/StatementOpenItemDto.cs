// <copyright file="StatementOpenItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An open item listed on a statement.
/// </summary>
/// <param name="ReceivableItemId">The open item.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OriginalAmount">The original amount.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="DaysPastDue">The days past the due date.</param>
/// <param name="IsOverdue">Whether the item is overdue.</param>
/// <param name="Status">The status.</param>
public sealed record StatementOpenItemDto(
    Guid ReceivableItemId,
    string DocumentType,
    string? DocumentNumber,
    DateOnly IssueDate,
    DateOnly DueDate,
    [property: FixedScaleDecimal(2)] decimal OriginalAmount,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    int DaysPastDue,
    bool IsOverdue,
    string Status);
