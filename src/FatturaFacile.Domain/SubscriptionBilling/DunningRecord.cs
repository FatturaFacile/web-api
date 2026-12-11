// <copyright file="DunningRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A dunning case of an overdue subscription invoice (table "sub_dunning_records", Laravel "DunningRecord"): the escalation level, the
/// collection retries and the log of what was done.
/// </summary>
public sealed class DunningRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest failure reason.</summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="DunningRecord"/> class, an open case at level 0.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="invoiceId">The overdue invoice.</param>
    /// <param name="dunningPolicyId">The policy in force, or <see langword="null"/> for the built-in one.</param>
    public DunningRecord(Guid subscriptionId, Guid invoiceId, Guid? dunningPolicyId)
    {
        SubscriptionId = subscriptionId;
        InvoiceId = invoiceId;
        DunningPolicyId = dunningPolicyId;
        Status = DunningRecordStatuses.Active;
        ActionTaken = DunningActions.Opened;
        CommunicationsLog = "[]";
    }

    /// <summary>Initializes a new instance of the <see cref="DunningRecord"/> class for the persistence layer.</summary>
    private DunningRecord()
    {
        Status = DunningRecordStatuses.Active;
        ActionTaken = DunningActions.Opened;
        CommunicationsLog = "[]";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the policy in force when the case was opened.</summary>
    public Guid? DunningPolicyId { get; }

    /// <summary>Gets the escalation level, from 0 to 4.</summary>
    public int DunningLevel { get; private set; }

    /// <summary>Gets the status, see <see cref="DunningRecordStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the last action, see <see cref="DunningActions"/>.</summary>
    public string ActionTaken { get; private set; }

    /// <summary>Gets the failed collections so far.</summary>
    public int RetryCount { get; private set; }

    /// <summary>Gets when the next collection is retried.</summary>
    public DateTime? NextRetryAt { get; private set; }

    /// <summary>Gets why the last collection failed.</summary>
    public string? LastFailureReason { get; private set; }

    /// <summary>Gets when the last action was taken.</summary>
    public DateTime? LastActionAt { get; private set; }

    /// <summary>Gets the days the invoice is overdue.</summary>
    public int DaysOverdue { get; private set; }

    /// <summary>Gets the log of what was done, as a JSON array.</summary>
    public string CommunicationsLog { get; private set; }

    /// <summary>Gets when the case was closed.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records a failed collection.</summary>
    /// <param name="retryCount">The failed collections, this one included.</param>
    /// <param name="nextRetryAt">When the next collection is retried, or <see langword="null"/> when no retry is left.</param>
    /// <param name="reason">Why it failed.</param>
    /// <param name="now">The moment.</param>
    /// <param name="log">The log with the entry of this failure.</param>
    public void RecordFailure(int retryCount, DateTime? nextRetryAt, string? reason, DateTime now, string log)
    {
        ArgumentNullException.ThrowIfNull(log);
        RetryCount = retryCount;
        NextRetryAt = nextRetryAt;
        LastFailureReason = reason is { Length: > ReasonMaxLength } ? reason[..ReasonMaxLength] : reason;
        LastActionAt = now;
        CommunicationsLog = log;
    }

    /// <summary>Stores the days the invoice is overdue.</summary>
    /// <param name="days">The days.</param>
    public void SetDaysOverdue(int days) => DaysOverdue = days;

    /// <summary>Announces a collection retry that is due: the date is cleared until the result arrives.</summary>
    /// <param name="now">The moment.</param>
    /// <param name="log">The log with the entry of the announcement.</param>
    public void AnnounceRetry(DateTime now, string log)
    {
        ArgumentNullException.ThrowIfNull(log);
        NextRetryAt = null;
        LastActionAt = now;
        CommunicationsLog = log;
    }

    /// <summary>Closes the case because its invoice is paid.</summary>
    /// <param name="now">The moment.</param>
    /// <param name="log">The log with the entry of the payment.</param>
    public void Resolve(DateTime now, string log)
    {
        ArgumentNullException.ThrowIfNull(log);
        Status = DunningRecordStatuses.Resolved;
        ResolvedAt = now;
        NextRetryAt = null;
        CommunicationsLog = log;
    }

    /// <summary>Raises the case to an escalation level.</summary>
    /// <param name="level">The level, from 1 to 4.</param>
    /// <param name="now">The moment.</param>
    /// <param name="log">The log with the entry of this action.</param>
    public void Escalate(int level, DateTime now, string log)
    {
        ArgumentNullException.ThrowIfNull(log);
        DunningLevel = level;
        ActionTaken = DunningActions.OfLevel(level);
        Status = DunningRecordStatuses.Active;
        LastActionAt = now;
        CommunicationsLog = log;
    }
}
