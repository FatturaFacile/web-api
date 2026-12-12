// <copyright file="RibaBatchListItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A Ri.Ba. collection batch in the list (Laravel "RibaPortfolioController::batches").
/// </summary>
/// <param name="Id">The payment batch.</param>
/// <param name="BatchReference">The reference.</param>
/// <param name="BankAccountId">The bank account the receipts are credited to.</param>
/// <param name="Status">The status of the batch.</param>
/// <param name="ExecutionDate">The day of the batch.</param>
/// <param name="TotalAmount">The sum of the receipts.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ItemCount">The number of receipts.</param>
public sealed record RibaBatchListItemDto(
    Guid Id,
    string BatchReference,
    Guid BankAccountId,
    string Status,
    DateOnly ExecutionDate,
    decimal TotalAmount,
    string Currency,
    int ItemCount);
