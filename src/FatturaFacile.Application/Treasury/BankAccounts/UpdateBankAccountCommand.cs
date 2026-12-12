// <copyright file="UpdateBankAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Changes a bank account ("PUT /api/v1/treasury/bank-accounts/{id}"); a field that is not sent stays as it is, and the IBAN, the
/// currency and the opening balance cannot be sent.
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
public sealed record UpdateBankAccountCommand(Guid BankAccountId) : ICommand<BankAccountDto>, ITransactionalRequest, IBankAccountBody
{
    /// <inheritdoc/>
    public Optional<string?> BankName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> BranchName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Iban { get; init; }

    /// <inheritdoc/>
    public Optional<string?> BicSwift { get; init; }

    /// <inheritdoc/>
    public Optional<string?> QrIban { get; init; }

    /// <inheritdoc/>
    public Optional<string?> QrIid { get; init; }

    /// <inheritdoc/>
    public Optional<string?> BesrId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PreferredPainVersion { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> ReconciliationTolerance { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> ReconciliationMaxFee { get; init; }

    /// <inheritdoc/>
    public Optional<string?> AccountNumber { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc/>
    public Optional<string?> AccountType { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> GlAccountId { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> OverdraftLimit { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> CreditLineLimit { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> OpeningBalance { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsDefault { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }
}
