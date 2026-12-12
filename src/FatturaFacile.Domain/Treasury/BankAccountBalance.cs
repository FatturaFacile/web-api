// <copyright file="BankAccountBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The balance of a bank account on a day, as the bank reports it (table "bank_account_balances", Laravel "BankAccountBalance"):
/// the open banking synchronization and the manual snapshots write it.
/// </summary>
public sealed class BankAccountBalance : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccountBalance"/> class.
    /// </summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="balanceDate">The day of the balance.</param>
    /// <param name="ledgerBalance">The booked balance.</param>
    /// <param name="availableBalance">The available balance.</param>
    public BankAccountBalance(Guid bankAccountId, DateOnly balanceDate, decimal ledgerBalance, decimal availableBalance)
    {
        BankAccountId = bankAccountId;
        BalanceDate = balanceDate;
        LedgerBalance = ledgerBalance;
        AvailableBalance = availableBalance;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccountBalance"/> class for the persistence layer.
    /// </summary>
    private BankAccountBalance()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the bank account.
    /// </summary>
    public Guid BankAccountId { get; }

    /// <summary>
    /// Gets the day of the balance.
    /// </summary>
    public DateOnly BalanceDate { get; }

    /// <summary>
    /// Gets the booked balance.
    /// </summary>
    public decimal LedgerBalance { get; }

    /// <summary>
    /// Gets the available balance.
    /// </summary>
    public decimal AvailableBalance { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
