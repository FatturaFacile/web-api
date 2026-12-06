// <copyright file="LedgerMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A movement of the receivables ledger of a customer.
/// </summary>
/// <param name="Date">The date of the movement.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="Kind">"document" or the kind of allocation.</param>
/// <param name="DocumentType">The document type or allocation type.</param>
/// <param name="Reference">The reference.</param>
/// <param name="ReceivableItemId">The open item.</param>
/// <param name="AllocationId">The allocation, for a settlement.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Debit">The debit amount.</param>
/// <param name="Credit">The credit amount.</param>
/// <param name="DueDate">The due date, for a document.</param>
/// <param name="Status">The status of the item.</param>
/// <param name="Balance">The running balance.</param>
public sealed record LedgerMovementDto(
    DateOnly Date,
    DateOnly ValueDate,
    string Kind,
    string DocumentType,
    string? Reference,
    Guid ReceivableItemId,
    Guid? AllocationId,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal Debit,
    [property: FixedScaleDecimal(2)] decimal Credit,
    DateOnly? DueDate,
    string Status,
    [property: FixedScaleDecimal(2)] decimal Balance);
