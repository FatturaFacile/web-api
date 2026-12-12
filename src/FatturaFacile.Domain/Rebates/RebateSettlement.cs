// <copyright file="RebateSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The settlement of the accrued rebate of an agreement, table "rebate_settlements" (Laravel "RebateSettlement"). A direct settlement
/// ("settle") is born settled; a settlement proposal of a supplier agreement follows the workflow draft, pending approval, approved, settled
/// (or cancelled) and carries the way it is executed, the VAT and the set-off.
/// </summary>
public sealed class RebateSettlement : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateSettlement"/> class, settled.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="amount">The settled amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="settlementType">The type, see <see cref="RebateSettlementTypes"/>.</param>
    /// <param name="creditNoteId">The credit note issued to the customer, or <see langword="null"/>.</param>
    /// <param name="settledOn">The settlement date.</param>
    /// <param name="notes">The notes, if any.</param>
    public RebateSettlement(Guid agreementId, decimal amount, string currency, string settlementType, Guid? creditNoteId, DateOnly settledOn, string? notes)
    {
        AgreementId = agreementId;
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = CatalogText.Required(currency, RebateAgreement.CurrencyLength, nameof(currency));
        SettlementType = RebateSettlementTypes.All.Contains(settlementType, StringComparer.Ordinal) ? settlementType : throw new ArgumentOutOfRangeException(nameof(settlementType), settlementType, "Unknown settlement type.");
        CreditNoteId = creditNoteId;
        SettledOn = settledOn;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        Status = RebateSettlementStatuses.Settled;
        Version = 1;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateSettlement"/> class for the persistence layer.</summary>
    private RebateSettlement()
    {
        Currency = string.Empty;
        SettlementType = RebateSettlementTypes.CreditNoteDraft;
        Status = RebateSettlementStatuses.Settled;
        Version = 1;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the settled amount, net of VAT.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the settlement type.</summary>
    public string SettlementType { get; }

    /// <summary>Gets the document the settlement issued: the credit note to the customer, or the charge invoice to the supplier.</summary>
    public Guid? CreditNoteId { get; private set; }

    /// <summary>Gets the settlement date: the day the proposal was made, then the day it was executed.</summary>
    public DateOnly SettledOn { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the way a proposal is executed, see <see cref="RebateExecutionModes"/>; <see langword="null"/> for a direct settlement.</summary>
    public string? ExecutionMode { get; private set; }

    /// <summary>Gets the amount with VAT of a proposal.</summary>
    public decimal? GrossAmount { get; private set; }

    /// <summary>Gets the VAT rate of a proposal.</summary>
    public decimal? TaxRate { get; private set; }

    /// <summary>Gets the VAT of a proposal.</summary>
    public decimal? TaxAmount { get; private set; }

    /// <summary>Gets the supplier invoice a proposal sets the rebate off against.</summary>
    public Guid? PassiveInvoiceId { get; private set; }

    /// <summary>Gets the amount that was set off against the supplier invoice.</summary>
    public decimal? SetOffAmount { get; private set; }

    /// <summary>Gets the ledger entry of the set-off.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets when the proposal was submitted for approval.</summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>Gets who approved the proposal.</summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>Gets when the proposal was approved.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets when the proposal was cancelled.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>
    /// Gets the version of the proposal, raised by every step: the optimistic concurrency token, which a caller may also send to detect
    /// that the proposal changed since it read it.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>Gets a value indicating whether the settlement is a proposal (it has an execution mode).</summary>
    public bool IsProposal => ExecutionMode is not null;

    /// <summary>
    /// Creates a settlement proposal of a supplier agreement, a draft.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="terms">The amount, the VAT, the way it is executed and the day.</param>
    /// <param name="notes">The notes, if any.</param>
    /// <returns>The proposal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The execution mode is unknown.</exception>
    public static RebateSettlement Propose(Guid agreementId, RebateProposalTerms terms, string? notes)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var proposal = new RebateSettlement(agreementId, terms.Amount, terms.Currency, RebateSettlementTypes.SupplierClaim, creditNoteId: null, terms.ProposedOn, notes)
        {
            Status = RebateSettlementStatuses.Draft,
            ExecutionMode = RebateExecutionModes.All.Contains(terms.ExecutionMode, StringComparer.Ordinal) ? terms.ExecutionMode : throw new ArgumentOutOfRangeException(nameof(terms), terms.ExecutionMode, "Unknown execution mode."),
            TaxRate = terms.TaxRate,
            TaxAmount = Math.Round(terms.TaxAmount, 2, MidpointRounding.AwayFromZero),
            PassiveInvoiceId = string.Equals(terms.ExecutionMode, RebateExecutionModes.ApSetOff, StringComparison.Ordinal) ? terms.PassiveInvoiceId : null,
        };
        proposal.GrossAmount = Math.Round(proposal.Amount + proposal.TaxAmount.Value, 2, MidpointRounding.AwayFromZero);
        return proposal;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Submits a draft proposal for approval.</summary>
    /// <param name="at">When.</param>
    public void Submit(DateTime at)
    {
        SubmittedAt = at;
        MoveTo(RebateSettlementStatuses.PendingApproval);
    }

    /// <summary>Approves a proposal that is pending approval.</summary>
    /// <param name="by">Who approves.</param>
    /// <param name="at">When.</param>
    public void Approve(Guid? by, DateTime at)
    {
        ApprovedBy = by;
        ApprovedAt = at;
        MoveTo(RebateSettlementStatuses.Approved);
    }

    /// <summary>Cancels a proposal that is not settled.</summary>
    /// <param name="at">When.</param>
    public void Cancel(DateTime at)
    {
        CancelledAt = at;
        MoveTo(RebateSettlementStatuses.Cancelled);
    }

    /// <summary>Executes an approved proposal.</summary>
    /// <param name="on">The day of the execution.</param>
    /// <param name="documentId">The charge invoice issued, if any.</param>
    /// <param name="setOffAmount">The amount set off against the supplier invoice, if any.</param>
    /// <param name="journalEntryId">The ledger entry of the set-off, if any.</param>
    public void Execute(DateOnly on, Guid? documentId, decimal? setOffAmount, Guid? journalEntryId)
    {
        SettledOn = on;
        CreditNoteId = documentId;
        SetOffAmount = setOffAmount;
        JournalEntryId = journalEntryId;
        MoveTo(RebateSettlementStatuses.Settled);
    }

    private void MoveTo(string status)
    {
        Status = status;
        Version++;
    }
}
