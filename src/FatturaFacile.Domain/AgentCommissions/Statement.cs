// <copyright file="Statement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A commission statement of an agent for a period (table "agc_statements"): the commissions released in the period with the
/// Enasarco, FIRR, withholding and VAT figures of the settlement. The lines are <see cref="StatementLine"/> rows. The lifecycle is
/// draft, approved, invoiced, paid, or void while it is draft or approved.
/// </summary>
public sealed class Statement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="Statement"/> class.
    /// </summary>
    /// <param name="agentProfileId">The agent.</param>
    /// <param name="number">The number, unique in the company.</param>
    /// <param name="periodType">The kind of period, one of <see cref="PeriodTypes"/>.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="currency">The currency.</param>
    public Statement(Guid agentProfileId, string number, string periodType, DateOnly periodStart, DateOnly periodEnd, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentException.ThrowIfNullOrWhiteSpace(periodType);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        AgentProfileId = agentProfileId;
        Number = number;
        PeriodType = periodType;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        Currency = currency;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the agent profile.</summary>
    public Guid AgentProfileId { get; }

    /// <summary>Gets the number.</summary>
    public string Number { get; }

    /// <summary>Gets the kind of period.</summary>
    public string PeriodType { get; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>Gets or sets the status, one of <see cref="StatementStatuses"/>.</summary>
    public string Status { get; set; } = StatementStatuses.Draft;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets or sets the net amount of the lines.</summary>
    public decimal BaseTotal { get; set; }

    /// <summary>Gets or sets the direct commissions.</summary>
    public decimal OwnCommissionTotal { get; set; }

    /// <summary>Gets or sets the commissions from sub-agents.</summary>
    public decimal OverrideCommissionTotal { get; set; }

    /// <summary>Gets or sets the reversals and credit notes.</summary>
    public decimal ClawbackTotal { get; set; }

    /// <summary>Gets or sets the gross commissions.</summary>
    public decimal GrossCommission { get; set; }

    /// <summary>Gets or sets the commissions subject to Enasarco.</summary>
    public decimal EnasarcoBase { get; set; }

    /// <summary>Gets or sets the Enasarco contribution of the agent.</summary>
    public decimal EnasarcoAgent { get; set; }

    /// <summary>Gets or sets the Enasarco contribution of the company.</summary>
    public decimal EnasarcoCompany { get; set; }

    /// <summary>Gets or sets the FIRR accrued.</summary>
    public decimal FirrAccrual { get; set; }

    /// <summary>Gets or sets the base of the withholding tax.</summary>
    public decimal WithholdingBase { get; set; }

    /// <summary>Gets or sets the withholding tax.</summary>
    public decimal WithholdingAmount { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the net cash due to the agent.</summary>
    public decimal NetPayable { get; set; }

    /// <summary>Gets or sets the commission blocked until the collections are reconciled.</summary>
    public decimal BlockedAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether the yearly Enasarco ceiling was reached.</summary>
    public bool MassimaleReached { get; set; }

    /// <summary>Gets or sets the fiscal figures frozen at the settlement.</summary>
    public JsonElement? FiscalSnapshot { get; set; }

    /// <summary>Gets or sets the user who approved the statement.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the statement was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the number of the self-billing document.</summary>
    public string? SelfBillingNumber { get; set; }

    /// <summary>Gets or sets the date of the self-billing document.</summary>
    public DateOnly? SelfBillingDate { get; set; }

    /// <summary>Gets or sets the data of the self-billing document.</summary>
    public JsonElement? SelfBillingPayload { get; set; }

    /// <summary>Gets or sets when the statement was paid.</summary>
    public DateTime? PaidAt { get; set; }

    /// <summary>Gets or sets the payment reference.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>Gets or sets when the statement was sent to the agent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the address the statement was sent to.</summary>
    public string? SentTo { get; set; }

    /// <summary>Gets or sets how many times the statement was sent.</summary>
    public int SentCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Approves the statement for payment.</summary>
    /// <param name="approvedBy">The user who approves it.</param>
    /// <param name="approvedAt">The instant of the approval.</param>
    public void Approve(Guid? approvedBy, DateTime approvedAt)
    {
        Status = StatementStatuses.Approved;
        ApprovedBy = approvedBy;
        ApprovedAt = approvedAt;
    }

    /// <summary>Voids the statement.</summary>
    public void Void() => Status = StatementStatuses.Void;

    /// <summary>Stores the number, the date and the data of the commission invoice (the self-billing document) and marks the statement invoiced.</summary>
    /// <param name="number">The number of the document.</param>
    /// <param name="date">The date of the document.</param>
    /// <param name="payload">The data of the document.</param>
    public void MarkInvoiced(string number, DateOnly date, JsonElement payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        Status = StatementStatuses.Invoiced;
        SelfBillingNumber = number;
        SelfBillingDate = date;
        SelfBillingPayload = payload;
    }

    /// <summary>Marks the statement paid.</summary>
    /// <param name="paidAt">When the money was paid.</param>
    /// <param name="reference">The payment reference, when there is one.</param>
    public void MarkPaid(DateTime paidAt, string? reference)
    {
        Status = StatementStatuses.Paid;
        PaidAt = paidAt;
        PaymentReference = reference;
    }

    /// <summary>Notes that the statement was e-mailed to the agent.</summary>
    /// <param name="recipient">The address it was sent to.</param>
    /// <param name="sentAt">The instant it was sent.</param>
    public void RecordDispatch(string recipient, DateTime sentAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipient);
        SentAt = sentAt;
        SentTo = recipient;
        SentCount++;
    }
}
