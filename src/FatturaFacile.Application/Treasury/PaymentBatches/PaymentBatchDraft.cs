// <copyright file="PaymentBatchDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// The header of a payment batch to create.
/// </summary>
/// <param name="Account">The bank account the payments leave.</param>
/// <param name="Reference">The reference of the batch, or <see langword="null"/> to generate one.</param>
/// <param name="Method">The payment method, a SEPA credit transfer when <see langword="null"/>.</param>
/// <param name="Format">The payment file format, derived from the method when <see langword="null"/>.</param>
/// <param name="ExecutionDate">The day the bank executes the payments.</param>
/// <param name="Currency">The currency, the one of the account when <see langword="null"/>.</param>
/// <param name="PreparedBy">The user who prepared the batch.</param>
public sealed record PaymentBatchDraft(
    BankAccount Account,
    string? Reference,
    string? Method,
    string? Format,
    DateOnly ExecutionDate,
    string? Currency,
    Guid? PreparedBy)
{
    /// <summary>Gets the pain.001 version, the default one when <see langword="null"/>.</summary>
    public string? PainVersion { get; init; }

    /// <summary>Gets what records the options of a payment file flow on the new batch.</summary>
    public Action<PaymentBatch>? Configure { get; init; }
}
