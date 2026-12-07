// <copyright file="BankStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// An imported bank statement (table "bank_statements"): the header of a camt.053 or camt.054 file, with the totals of its lines
/// and the progress of their reconciliation.
/// </summary>
/// <param name="sourceFormat">The format of the file, one of the source formats of <see cref="BankingVocabulary"/>.</param>
/// <param name="accountIban">The IBAN of the account the statement belongs to.</param>
/// <param name="statementDate">The date of the statement.</param>
/// <param name="currency">The ISO 4217 currency code.</param>
public sealed class BankStatement(string sourceFormat, string accountIban, DateOnly statementDate, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the content hash (SHA-256 in hexadecimal).
    /// </summary>
    public const int HashLength = 64;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the format of the file.
    /// </summary>
    public string SourceFormat { get; } = CatalogText.Required(sourceFormat, 20, nameof(sourceFormat));

    /// <summary>
    /// Gets the IBAN of the account of the statement.
    /// </summary>
    public string AccountIban { get; } = CatalogText.Required(accountIban, BankAccount.IbanMaxLength, nameof(accountIban));

    /// <summary>
    /// Gets the date of the statement.
    /// </summary>
    public DateOnly StatementDate { get; } = statementDate;

    /// <summary>
    /// Gets the opening balance, when the file states it.
    /// </summary>
    public decimal? OpeningBalance { get; private set; }

    /// <summary>
    /// Gets the closing balance, when the file states it.
    /// </summary>
    public decimal? ClosingBalance { get; private set; }

    /// <summary>
    /// Gets the currency of the statement.
    /// </summary>
    public string Currency { get; } = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();

    /// <summary>
    /// Gets the number of lines stored.
    /// </summary>
    public int TotalEntries { get; private set; }

    /// <summary>
    /// Gets the number of lines of the file that were skipped because they had been imported before.
    /// </summary>
    public int DuplicateLines { get; private set; }

    /// <summary>
    /// Gets the sum of the credits.
    /// </summary>
    public decimal TotalCredits { get; private set; }

    /// <summary>
    /// Gets the sum of the debits.
    /// </summary>
    public decimal TotalDebits { get; private set; }

    /// <summary>
    /// Gets the reconciliation status, one of <see cref="BankingVocabulary.StatementStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = BankingVocabulary.Draft;

    /// <summary>
    /// Gets the hash of the file, which tells that the same file is uploaded twice.
    /// </summary>
    public string? ContentHash { get; private set; }

    /// <summary>
    /// Gets the bank account the statement is filed under, when its IBAN is known.
    /// </summary>
    public Guid? BankAccountId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the balances of the file.
    /// </summary>
    /// <param name="openingBalance">The opening balance, if stated.</param>
    /// <param name="closingBalance">The closing balance, if stated.</param>
    public void SetBalances(decimal? openingBalance, decimal? closingBalance)
    {
        OpeningBalance = openingBalance;
        ClosingBalance = closingBalance;
    }

    /// <summary>
    /// Records the hash of the file and the bank account the statement is filed under.
    /// </summary>
    /// <param name="contentHash">The SHA-256 hash of the file in hexadecimal.</param>
    /// <param name="bankAccountId">The bank account, or <see langword="null"/> when no account has the IBAN of the statement.</param>
    public void SetSource(string contentHash, Guid? bankAccountId)
    {
        ContentHash = CatalogText.Required(contentHash, HashLength, nameof(contentHash));
        BankAccountId = bankAccountId;
    }

    /// <summary>
    /// Records the totals of the lines.
    /// </summary>
    /// <param name="entries">The number of lines stored.</param>
    /// <param name="duplicates">The number of lines skipped as duplicates.</param>
    /// <param name="credits">The sum of the credits.</param>
    /// <param name="debits">The sum of the debits.</param>
    /// <exception cref="ArgumentOutOfRangeException">A number is negative.</exception>
    public void SetTotals(int entries, int duplicates, decimal credits, decimal debits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(entries);
        ArgumentOutOfRangeException.ThrowIfNegative(duplicates);
        ArgumentOutOfRangeException.ThrowIfNegative(credits);
        ArgumentOutOfRangeException.ThrowIfNegative(debits);
        TotalEntries = entries;
        DuplicateLines = duplicates;
        TotalCredits = credits;
        TotalDebits = debits;
    }

    /// <summary>
    /// Derives the status from the number of lines that are reconciled.
    /// </summary>
    /// <param name="reconciledLines">The number of reconciled lines.</param>
    public void ApplyReconciliation(int reconciledLines) =>
        Status = reconciledLines <= 0 ? BankingVocabulary.Draft : AllOrSome(reconciledLines);

    private string AllOrSome(int reconciledLines) =>
        reconciledLines >= TotalEntries ? BankingVocabulary.Reconciled : BankingVocabulary.PartiallyReconciled;
}
