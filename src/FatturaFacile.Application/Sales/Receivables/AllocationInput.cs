// <copyright file="AllocationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// One allocation of a receivables allocation request.
/// </summary>
/// <param name="ReceivableItemId">The open item that is settled.</param>
/// <param name="Type">The kind of settlement ("payment", "credit_note", "debit_adjustment", "write_off" or "discount").</param>
/// <param name="Amount">The amount, greater than zero.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="SourceId">The payment ledger entry or the credit note that funds the allocation.</param>
/// <param name="Reference">The reference shown in the ledger.</param>
/// <param name="Notes">The notes.</param>
public sealed record AllocationInput(
    Guid ReceivableItemId,
    string Type,
    decimal Amount,
    DateOnly ValueDate,
    Guid? SourceId,
    string? Reference,
    string? Notes);
