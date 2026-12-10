// <copyright file="InventoryCountEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One count of one line of a count session (the legacy "inventory_count_entries"): every round of a count is stored, and the
/// client entry id of an offline device makes a resend change nothing.
/// </summary>
/// <param name="sessionId">The session.</param>
/// <param name="lineId">The line.</param>
/// <param name="round">The count round (0 for the first count).</param>
/// <param name="countedQuantity">The quantity found.</param>
public sealed class InventoryCountEntry(Guid sessionId, Guid lineId, int round, decimal countedQuantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the device id.
    /// </summary>
    public const int DeviceMaxLength = 100;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 1000;

    private InventoryCountEntry()
        : this(Guid.Empty, Guid.Empty, round: 0, countedQuantity: 0m)
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the session.
    /// </summary>
    public Guid InventoryCountSessionId { get; } = sessionId;

    /// <summary>
    /// Gets the line.
    /// </summary>
    public Guid InventoryCountLineId { get; } = lineId;

    /// <summary>
    /// Gets the count round (0 for the first count).
    /// </summary>
    public int Round { get; } = round;

    /// <summary>
    /// Gets the quantity found.
    /// </summary>
    public decimal CountedQuantity { get; } = countedQuantity;

    /// <summary>
    /// Gets the counter.
    /// </summary>
    public Guid? CountedBy { get; private set; }

    /// <summary>
    /// Gets when the quantity was counted.
    /// </summary>
    public DateTime CountedAt { get; private set; }

    /// <summary>
    /// Gets the id the offline client gave to the entry.
    /// </summary>
    public Guid? ClientEntryId { get; private set; }

    /// <summary>
    /// Gets the device that recorded the entry.
    /// </summary>
    public string? DeviceId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stamps who counted, when and with which device.
    /// </summary>
    /// <param name="countedBy">The counter.</param>
    /// <param name="countedAt">When it was counted.</param>
    /// <param name="clientEntryId">The id the client gave to the entry.</param>
    /// <param name="deviceId">The device.</param>
    /// <param name="notes">The notes.</param>
    public void Stamp(Guid? countedBy, DateTime countedAt, Guid? clientEntryId, string? deviceId, string? notes)
    {
        CountedBy = countedBy;
        CountedAt = countedAt;
        ClientEntryId = clientEntryId;
        DeviceId = deviceId;
        Notes = notes;
    }
}
