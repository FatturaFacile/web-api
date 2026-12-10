// <copyright file="InventoryCountEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// An entry of the audit trail of a count session (table "inventory_count_events"): what happened to the session or to one of its
/// lines, and who did it.
/// </summary>
/// <param name="sessionId">The count session.</param>
/// <param name="eventName">The event, for example "session_opened".</param>
/// <param name="userId">The user behind the event, if any.</param>
public sealed class InventoryCountEvent(Guid sessionId, string eventName, Guid? userId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The event of an opened session.
    /// </summary>
    public const string SessionOpened = "session_opened";

    /// <summary>
    /// The event of a cancelled session.
    /// </summary>
    public const string SessionCancelled = "session_cancelled";

    /// <summary>
    /// The event of a frozen session.
    /// </summary>
    public const string StockFrozen = "stock_frozen";

    /// <summary>
    /// The event of a released freeze.
    /// </summary>
    public const string StockUnfrozen = "stock_unfrozen";

    /// <summary>
    /// The event of an assignment.
    /// </summary>
    public const string Assigned = "assigned";

    /// <summary>
    /// The event of a line sent back for a recount.
    /// </summary>
    public const string RecountRequested = "recount_requested";

    /// <summary>
    /// The event of the differences sent to approval.
    /// </summary>
    public const string DifferencesSubmitted = "differences_submitted";

    /// <summary>
    /// The event of an approved level.
    /// </summary>
    public const string LevelApproved = "level_approved";

    /// <summary>
    /// The event of a rejected level.
    /// </summary>
    public const string LevelRejected = "level_rejected";

    /// <summary>
    /// The event of the differences posted to the stock.
    /// </summary>
    public const string DifferencesPosted = "differences_posted";

    /// <summary>
    /// The maximum length of an event name.
    /// </summary>
    public const int EventMaxLength = 100;

    private InventoryCountEvent()
        : this(Guid.Empty, string.Empty, userId: null)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the count session.
    /// </summary>
    public Guid InventoryCountSessionId { get; } = sessionId;

    /// <summary>
    /// Gets the line the event concerns, if any.
    /// </summary>
    public Guid? InventoryCountLineId { get; private set; }

    /// <summary>
    /// Gets the event.
    /// </summary>
    public string Event { get; } = eventName;

    /// <summary>
    /// Gets the user behind the event, if any.
    /// </summary>
    public Guid? UserId { get; } = userId;

    /// <summary>
    /// Gets the JSON of the details of the event, if any.
    /// </summary>
    public string? Payload { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the line and the details of the event.
    /// </summary>
    /// <param name="lineId">The line, if any.</param>
    /// <param name="payload">The JSON of the details.</param>
    public void Detail(Guid? lineId, string? payload)
    {
        InventoryCountLineId = lineId;
        Payload = payload;
    }
}
