// <copyright file="IBankAccountBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// The fields of the bank account form, shared by the create and the update command (Laravel "StoreBankAccountRequest").
/// </summary>
public interface IBankAccountBody
{
    /// <summary>Gets the name of the bank.</summary>
    public Optional<string?> BankName { get; }

    /// <summary>Gets the branch.</summary>
    public Optional<string?> BranchName { get; }

    /// <summary>Gets the IBAN; it cannot be sent on an update.</summary>
    public Optional<string?> Iban { get; }

    /// <summary>Gets the BIC.</summary>
    public Optional<string?> BicSwift { get; }

    /// <summary>Gets the QR-IBAN.</summary>
    public Optional<string?> QrIban { get; }

    /// <summary>Gets the institution identifier of the QR-IBAN.</summary>
    public Optional<string?> QrIid { get; }

    /// <summary>Gets the BESR participant number.</summary>
    public Optional<string?> BesrId { get; }

    /// <summary>Gets the preferred pain.001 version, "03" or "09".</summary>
    public Optional<string?> PreferredPainVersion { get; }

    /// <summary>Gets the amount difference the automatic reconciliation accepts.</summary>
    public Optional<decimal?> ReconciliationTolerance { get; }

    /// <summary>Gets the largest bank fee the reconciliation deducts.</summary>
    public Optional<decimal?> ReconciliationMaxFee { get; }

    /// <summary>Gets the local account number.</summary>
    public Optional<string?> AccountNumber { get; }

    /// <summary>Gets the currency; it cannot be sent on an update.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the type of the account.</summary>
    public Optional<string?> AccountType { get; }

    /// <summary>Gets the ledger account of the bank.</summary>
    public Optional<Guid?> GlAccountId { get; }

    /// <summary>Gets the overdraft limit.</summary>
    public Optional<decimal?> OverdraftLimit { get; }

    /// <summary>Gets the credit line limit.</summary>
    public Optional<decimal?> CreditLineLimit { get; }

    /// <summary>Gets the opening balance; it cannot be sent on an update.</summary>
    public Optional<decimal?> OpeningBalance { get; }

    /// <summary>Gets a value indicating whether the account is the default one.</summary>
    public Optional<bool?> IsDefault { get; }

    /// <summary>Gets a value indicating whether the account is in use; it is ignored on creation, where the account opens active.</summary>
    public Optional<bool?> IsActive { get; }
}
