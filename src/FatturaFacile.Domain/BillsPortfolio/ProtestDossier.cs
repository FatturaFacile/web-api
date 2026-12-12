// <copyright file="ProtestDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The case of a recalled, unpaid or protested effect, table "protest_dossiers" (Laravel "ProtestDossier").
/// </summary>
/// <param name="caseNumber">The case number.</param>
/// <param name="portfolioEffectId">The effect.</param>
/// <param name="kind">Why it came back (see <see cref="DossierKinds"/>).</param>
/// <param name="eventDate">The day of the event.</param>
public sealed class ProtestDossier(string caseNumber, Guid portfolioEffectId, string kind, DateOnly eventDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the case number.</summary>
    public string CaseNumber { get; } = caseNumber;

    /// <summary>Gets the effect.</summary>
    public Guid PortfolioEffectId { get; } = portfolioEffectId;

    /// <summary>Gets the kind.</summary>
    public string Kind { get; } = kind;

    /// <summary>Gets the day of the event.</summary>
    public DateOnly EventDate { get; } = eventDate;

    /// <summary>Gets the customer of a receivable effect.</summary>
    public Guid? CustomerId { get; private set; }

    /// <summary>Gets the reason code.</summary>
    public string? ReasonCode { get; private set; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; private set; }

    /// <summary>Gets the notary.</summary>
    public string? NotaryName { get; private set; }

    /// <summary>Gets the nominal amount of the effect.</summary>
    public decimal NominalAmount { get; private set; }

    /// <summary>Gets the bank fees.</summary>
    public decimal BankFeesAmount { get; private set; }

    /// <summary>Gets the protest fees.</summary>
    public decimal ProtestFeesAmount { get; private set; }

    /// <summary>Gets the default interest.</summary>
    public decimal DefaultInterestAmount { get; private set; }

    /// <summary>Gets the costs charged to the customer.</summary>
    public decimal TotalRechargedAmount { get; private set; }

    /// <summary>Gets a value indicating whether the fees are outside VAT.</summary>
    public bool FeesVatExempt { get; } = true;

    /// <summary>Gets a value indicating whether the commercial credit of the customer was blocked.</summary>
    public bool CreditBlockApplied { get; private set; }

    /// <summary>Gets the recovery status (see <see cref="RecoveryStatuses"/>).</summary>
    public string RecoveryStatus { get; private set; } = RecoveryStatuses.Open;

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the reopened installments, as a JSON array of identifiers.</summary>
    public string? ReopenedInstallmentIds { get; private set; }

    /// <summary>Gets the debit note of the costs.</summary>
    public Guid? PenaltyDebitNoteId { get; private set; }

    /// <summary>Gets the status of the effect before the event.</summary>
    public string? PreviousStatus { get; private set; }

    /// <summary>Gets the day the case was closed.</summary>
    public DateOnly? ClosedAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets who and why.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="previousStatus">The status of the effect before.</param>
    /// <param name="reasonCode">The reason code.</param>
    /// <param name="reason">The reason.</param>
    public void Explain(Guid? customerId, string previousStatus, string? reasonCode, string? reason)
    {
        CustomerId = customerId;
        PreviousStatus = previousStatus;
        ReasonCode = reasonCode;
        Reason = reason;
    }

    /// <summary>Sets the figures of the case.</summary>
    /// <param name="nominal">The nominal.</param>
    /// <param name="bankFees">The bank fees.</param>
    /// <param name="protestFees">The protest fees.</param>
    /// <param name="defaultInterest">The default interest.</param>
    /// <param name="recharged">The costs charged to the customer.</param>
    public void SetAmounts(decimal nominal, decimal bankFees, decimal protestFees, decimal defaultInterest, decimal recharged)
    {
        NominalAmount = nominal;
        BankFeesAmount = bankFees;
        ProtestFeesAmount = protestFees;
        DefaultInterestAmount = defaultInterest;
        TotalRechargedAmount = recharged;
    }

    /// <summary>Links the ledger entry and the reopened installments.</summary>
    /// <param name="journalEntryId">The entry.</param>
    /// <param name="reopenedInstallmentIds">The installments, as JSON.</param>
    public void Link(Guid? journalEntryId, string? reopenedInstallmentIds)
    {
        JournalEntryId = journalEntryId;
        ReopenedInstallmentIds = reopenedInstallmentIds;
    }

    /// <summary>Records that the customer credit was blocked.</summary>
    public void RecordCreditBlock() => CreditBlockApplied = true;

    /// <summary>Changes the free details.</summary>
    /// <param name="notaryName">The notary.</param>
    /// <param name="notes">The notes.</param>
    public void Annotate(string? notaryName, string? notes)
    {
        NotaryName = notaryName;
        Notes = notes;
    }

    /// <summary>Moves the recovery on.</summary>
    /// <param name="status">The new status.</param>
    /// <param name="today">The closing day, kept only for a closed case.</param>
    public void MoveTo(string status, DateOnly today)
    {
        RecoveryStatus = status;
        ClosedAt = string.Equals(status, RecoveryStatuses.Closed, StringComparison.Ordinal) ? today : null;
    }

    /// <summary>Moves the case to "charged back" with its debit note.</summary>
    /// <param name="noteId">The note.</param>
    public void ChargeBack(Guid noteId)
    {
        RecoveryStatus = RecoveryStatuses.Recharged;
        PenaltyDebitNoteId = noteId;
    }
}
