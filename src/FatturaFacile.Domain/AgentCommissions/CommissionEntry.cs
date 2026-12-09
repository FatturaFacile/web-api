// <copyright file="CommissionEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// One commission of the ledger: what an agent earns on one invoice line, with the rule and the rate of the moment frozen on
/// it (table "agc_entries"). Credit notes never create entries: they reduce the effective commission of the invoice they correct.
/// </summary>
public sealed class CommissionEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CommissionEntry"/> class. The base and the commission follow with
    /// <see cref="SetAmounts(decimal, decimal)"/>.
    /// </summary>
    /// <param name="agentProfileId">The agent the commission belongs to.</param>
    /// <param name="role">The role, one of <see cref="EntryRoles"/>.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="invoiceItemId">The invoice line.</param>
    /// <param name="accrualBasis">The accrual basis, one of <see cref="AccrualBases"/>.</param>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="accruedOn">The date of the invoice.</param>
    public CommissionEntry(Guid agentProfileId, string role, Guid invoiceId, Guid invoiceItemId, string accrualBasis, string currency, DateOnly accruedOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentException.ThrowIfNullOrWhiteSpace(accrualBasis);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        AgentProfileId = agentProfileId;
        Role = role;
        InvoiceId = invoiceId;
        InvoiceItemId = invoiceItemId;
        AccrualBasis = accrualBasis;
        Currency = currency;
        AccruedOn = accruedOn;
        Status = string.Equals(accrualBasis, AccrualBases.Invoiced, StringComparison.Ordinal) ? EntryStatuses.Eligible : EntryStatuses.PendingCollection;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the agent profile the commission belongs to.</summary>
    public Guid AgentProfileId { get; }

    /// <summary>Gets the role of the entry.</summary>
    public string Role { get; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the invoice line.</summary>
    public Guid InvoiceItemId { get; }

    /// <summary>Gets or sets the primary entry a parent override derives from.</summary>
    public Guid? SourceEntryId { get; set; }

    /// <summary>Gets or sets the rule that was applied, when one matched.</summary>
    public Guid? RuleId { get; set; }

    /// <summary>Gets the accrual basis of the entry.</summary>
    public string AccrualBasis { get; }

    /// <summary>Gets the currency of the invoice.</summary>
    public string Currency { get; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly AccruedOn { get; }

    /// <summary>Gets the net amount of the invoice line.</summary>
    public decimal BaseAmount { get; private set; }

    /// <summary>Gets or sets the rate applied, in percent (the effective rate of a tiered rule).</summary>
    public decimal? Rate { get; set; }

    /// <summary>Gets the commission before credit notes.</summary>
    public decimal CommissionAmount { get; private set; }

    /// <summary>Gets the part of the commission cancelled by credit notes or by voiding the invoice.</summary>
    public decimal CreditedAmount { get; private set; }

    /// <summary>Gets the part of the effective commission the agent may be paid.</summary>
    public decimal EligibleAmount { get; private set; }

    /// <summary>Gets the part that was already paid in statements.</summary>
    public decimal SettledAmount { get; private set; }

    /// <summary>Gets the share of the amount due that was collected.</summary>
    public decimal CollectedRatio { get; private set; }

    /// <summary>Gets the share of the amount due that was collected and reconciled with the bank.</summary>
    public decimal ReconciledRatio { get; private set; }

    /// <summary>Gets the status of the entry.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the commission after credit notes.</summary>
    public decimal EffectiveAmount => CommissionAmount - CreditedAmount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the base and the commission of the line.</summary>
    /// <param name="baseAmount">The net amount of the line.</param>
    /// <param name="commissionAmount">The commission before credit notes.</param>
    public void SetAmounts(decimal baseAmount, decimal commissionAmount)
    {
        BaseAmount = baseAmount;
        CommissionAmount = commissionAmount;
    }

    /// <summary>Stores the outcome of the re-evaluation of the entry against the invoice.</summary>
    /// <param name="creditedAmount">The credited part of the commission.</param>
    /// <param name="eligibleAmount">The payable part of the effective commission.</param>
    /// <param name="collectedRatio">The collected share of the amount due.</param>
    /// <param name="reconciledRatio">The reconciled share of the amount due.</param>
    /// <param name="status">The status, one of <see cref="EntryStatuses"/>.</param>
    public void ApplyEligibility(decimal creditedAmount, decimal eligibleAmount, decimal collectedRatio, decimal reconciledRatio, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        CreditedAmount = creditedAmount;
        EligibleAmount = eligibleAmount;
        CollectedRatio = collectedRatio;
        ReconciledRatio = reconciledRatio;
        Status = status;
    }

    /// <summary>Stores how much of the entry was paid in statements.</summary>
    /// <param name="settledAmount">The paid amount.</param>
    public void RecordSettled(decimal settledAmount) => SettledAmount = settledAmount;

    /// <summary>
    /// Adds the part of the entry that a statement pays. The entry becomes settled when everything that is eligible, and the whole
    /// effective commission, has been paid (Laravel "StatementService::settledStatus").
    /// </summary>
    /// <param name="amount">The amount of the statement line, negative for a clawback.</param>
    public void AddStatementPayment(decimal amount)
    {
        var settled = CommissionMath.Round(SettledAmount + amount);
        SettledAmount = settled;
        if (settled == EligibleAmount && EligibleAmount == EffectiveAmount && settled != 0m)
        {
            Status = EntryStatuses.Settled;
        }
    }

    /// <summary>
    /// Takes back the part of the entry that a voided statement paid; a settled entry becomes eligible again.
    /// </summary>
    /// <param name="amount">The amount of the statement line.</param>
    public void RemoveStatementPayment(decimal amount)
    {
        SettledAmount = CommissionMath.Round(SettledAmount - amount);
        if (string.Equals(Status, EntryStatuses.Settled, StringComparison.Ordinal))
        {
            Status = EntryStatuses.Eligible;
        }
    }
}
