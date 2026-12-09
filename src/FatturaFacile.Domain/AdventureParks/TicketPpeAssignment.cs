// <copyright file="TicketPpeAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A PPE item handed to a participant of a ticket, until it is returned.
/// </summary>
/// <param name="ticketId">The ticket.</param>
/// <param name="participantId">The participant.</param>
/// <param name="ppeAssetId">The item.</param>
/// <param name="assignedAt">When it was handed out.</param>
public sealed class TicketPpeAssignment(Guid ticketId, Guid participantId, Guid ppeAssetId, DateTime assignedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; } = ticketId;

    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; } = participantId;

    /// <summary>Gets the item.</summary>
    public Guid PpeAssetId { get; } = ppeAssetId;

    /// <summary>Gets when it was handed out.</summary>
    public DateTime AssignedAt { get; } = assignedAt;

    /// <summary>Gets when it came back, or <see langword="null"/> while it is out.</summary>
    public DateTime? ReturnedAt { get; private set; }

    /// <summary>Gets the hours of use recorded on return.</summary>
    public decimal? UsageHours { get; private set; }

    /// <summary>Gets a value indicating whether the item is still out.</summary>
    public bool IsOpen => ReturnedAt is null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the return of the item.</summary>
    /// <param name="at">When it came back.</param>
    /// <param name="usageHours">The hours of use.</param>
    public void Close(DateTime at, decimal usageHours)
    {
        ReturnedAt = at;
        UsageHours = Math.Round(usageHours, 2, MidpointRounding.AwayFromZero);
    }
}
