// <copyright file="IntercompanyFunding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A transfer of funds between two bank accounts of the group, by hand or as the sweep of a cash pool, table "intercompany_funding"
/// (Laravel "IntercompanyFunding").
/// </summary>
public sealed class IntercompanyFunding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a transfer that took place.</summary>
    public const string Executed = "executed";

    /// <summary>The interest rate a transfer takes when none is stated (2.5 percent).</summary>
    public const decimal DefaultInterestRate = 0.0250m;

    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyFunding"/> class, executed.
    /// </summary>
    /// <param name="cashPoolId">The cash pool the transfer sweeps, if any.</param>
    /// <param name="sourceBankAccountId">The bank account the money leaves.</param>
    /// <param name="destinationBankAccountId">The bank account the money reaches.</param>
    /// <param name="transferAmount">The positive amount.</param>
    /// <param name="transferDate">The day of the transfer.</param>
    /// <param name="interestRate">The intercompany interest rate, as a fraction (0.025 is 2.5 percent).</param>
    public IntercompanyFunding(Guid? cashPoolId, Guid sourceBankAccountId, Guid destinationBankAccountId, decimal transferAmount, DateOnly transferDate, decimal interestRate)
    {
        CashPoolId = cashPoolId;
        SourceBankAccountId = sourceBankAccountId;
        DestinationBankAccountId = destinationBankAccountId;
        TransferAmount = transferAmount;
        TransferDate = transferDate;
        IntercompanyInterestRate = interestRate;
        Status = Executed;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyFunding"/> class for the persistence layer.
    /// </summary>
    private IntercompanyFunding()
    {
        Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the cash pool the transfer sweeps.</summary>
    public Guid? CashPoolId { get; }

    /// <summary>Gets the bank account the money leaves.</summary>
    public Guid SourceBankAccountId { get; }

    /// <summary>Gets the bank account the money reaches.</summary>
    public Guid DestinationBankAccountId { get; }

    /// <summary>Gets the amount.</summary>
    public decimal TransferAmount { get; }

    /// <summary>Gets the day of the transfer.</summary>
    public DateOnly TransferDate { get; }

    /// <summary>Gets the intercompany interest rate.</summary>
    public decimal IntercompanyInterestRate { get; }

    /// <summary>Gets the journal entry of the transfer, or <see langword="null"/> when neither bank is linked to the ledger.</summary>
    public Guid? GlJournalEntryId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the journal entry of the transfer.
    /// </summary>
    /// <param name="journalEntryId">The journal entry.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => GlJournalEntryId = journalEntryId;
}
