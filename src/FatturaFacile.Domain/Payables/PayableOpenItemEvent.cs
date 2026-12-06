// <copyright file="PayableOpenItemEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// One entry of the audit history of a supplier open item (table "ap_open_item_events"): a proposal, a hold, a release, a
/// payment.
/// </summary>
/// <param name="openItemId">The open item.</param>
/// <param name="eventName">The event ("proposed", "authorized", "disputed", "blocked", "released", "paid", ...).</param>
/// <param name="occurredAt">When it happened (UTC).</param>
public sealed class PayableOpenItemEvent(Guid openItemId, string eventName, DateTime occurredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The event of a manual item registered in the ledger.</summary>
    public const string Created = "created";

    /// <summary>The event of a change of the cash discount terms of a document.</summary>
    public const string SkontoTermsChanged = "skonto_terms_changed";

    /// <summary>The event of an item put in dispute.</summary>
    public const string Disputed = "disputed";

    /// <summary>The event of an item put under administrative block.</summary>
    public const string Blocked = "blocked";

    /// <summary>The event of a released hold.</summary>
    public const string Released = "released";

    /// <summary>The event of an item reserved by a draft run.</summary>
    public const string Proposed = "proposed";

    /// <summary>The event of an item authorized by the CFO.</summary>
    public const string AuthorizedEvent = "authorized";

    /// <summary>The event of an item settled.</summary>
    public const string PaidEvent = "paid";

    /// <summary>The event of an item partly settled.</summary>
    public const string PartiallyPaidEvent = "partially_paid";

    /// <summary>The event of an item freed because its run was rejected.</summary>
    public const string RunRejected = "run_rejected";

    /// <summary>The event of an item freed because its run was cancelled.</summary>
    public const string RunCancelled = "run_cancelled";

    /// <summary>The event of an item freed because its invoice was taken out of a draft run.</summary>
    public const string RunItemRemoved = "removed_from_run";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the open item.
    /// </summary>
    public Guid OpenItemId { get; } = openItemId;

    /// <summary>
    /// Gets the event.
    /// </summary>
    public string EventName { get; } = eventName;

    /// <summary>
    /// Gets when the event happened.
    /// </summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <summary>
    /// Gets the status before the event.
    /// </summary>
    public string? FromStatus { get; private set; }

    /// <summary>
    /// Gets the status after the event.
    /// </summary>
    public string? ToStatus { get; private set; }

    /// <summary>
    /// Gets the audited reason.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets who caused the event.
    /// </summary>
    public Guid? ActorId { get; private set; }

    /// <summary>
    /// Gets the context of the event as a JSON object.
    /// </summary>
    public string? Context { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the change the event records.
    /// </summary>
    /// <param name="from">The status before.</param>
    /// <param name="to">The status after.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="actorId">Who.</param>
    /// <param name="context">The JSON context, or <see langword="null"/>.</param>
    public void Describe(string? from, string? to, string? reason, Guid? actorId, string? context)
    {
        FromStatus = from;
        ToStatus = to;
        Reason = reason;
        ActorId = actorId;
        Context = context;
    }
}
