// <copyright file="PortalMovementRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A movement request of a customer (table "portal_movement_requests"): what the customer asks the warehouse to do with the stock it
/// keeps there (take it out, move it or return goods), and what the warehouse answered.
/// </summary>
/// <param name="contactId">The customer.</param>
/// <param name="warehouseId">The warehouse that keeps the stock.</param>
/// <param name="stockItemId">The item.</param>
/// <param name="requestType">The kind of request: "withdrawal", "transfer" or "return".</param>
/// <param name="quantity">The quantity.</param>
public sealed class PortalMovementRequest(Guid contactId, Guid warehouseId, Guid stockItemId, string requestType, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a request nobody answered yet.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The status of an approved request.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The status of a rejected request.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The request type of goods the customer returns: the stock is reserved when they arrive, not before.
    /// </summary>
    public const string Return = "return";

    /// <summary>
    /// The maximum length of a decision note.
    /// </summary>
    public const int DecisionNoteMaxLength = 1000;

    /// <summary>
    /// The statuses a request can have.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = [Pending, Approved, Rejected];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot, if the request names one.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <summary>
    /// Gets the kind of request.
    /// </summary>
    public string RequestType { get; } = requestType;

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the day the customer wants the movement.
    /// </summary>
    public DateOnly? RequestedDate { get; private set; }

    /// <summary>
    /// Gets the notes of the customer.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Pending;

    /// <summary>
    /// Gets the user who decided.
    /// </summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>
    /// Gets when the request was decided.
    /// </summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>
    /// Gets the note of the decision.
    /// </summary>
    public string? DecisionNote { get; private set; }

    /// <summary>
    /// Gets the reservation made when the request was approved.
    /// </summary>
    public Guid? StockReservationId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the request is still waiting for an answer.
    /// </summary>
    public bool IsPending => string.Equals(Status, Pending, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional details of the request.
    /// </summary>
    /// <param name="lotId">The lot.</param>
    /// <param name="requestedDate">The day the customer wants the movement.</param>
    /// <param name="notes">The notes.</param>
    public void Detail(Guid? lotId, DateOnly? requestedDate, string? notes)
    {
        LotId = lotId;
        RequestedDate = requestedDate;
        Notes = notes;
    }

    /// <summary>
    /// Approves the request.
    /// </summary>
    /// <param name="userId">The user who decides.</param>
    /// <param name="at">When.</param>
    /// <param name="note">The note of the decision.</param>
    /// <param name="reservationId">The reservation that holds the stock, if any.</param>
    public void Approve(Guid? userId, DateTime at, string? note, Guid? reservationId)
    {
        Decide(Approved, userId, at, note);
        StockReservationId = reservationId;
    }

    /// <summary>
    /// Rejects the request.
    /// </summary>
    /// <param name="userId">The user who decides.</param>
    /// <param name="at">When.</param>
    /// <param name="note">The note of the decision.</param>
    public void Reject(Guid? userId, DateTime at, string? note) => Decide(Rejected, userId, at, note);

    private void Decide(string status, Guid? userId, DateTime at, string? note)
    {
        Status = status;
        DecidedBy = userId;
        DecidedAt = at;
        DecisionNote = note;
    }
}
