// <copyright file="RosterShiftSwapRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>A request to swap a shift with a colleague, or to hand it to any qualified colleague (a broadcast).</summary>
public sealed class RosterShiftSwapRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee who offers the shift.</summary>
    public Guid RequesterEmployeeId { get; set; }

    /// <summary>Gets or sets the colleague the shift is offered to, or null for a broadcast.</summary>
    public Guid? TargetPeerEmployeeId { get; set; }

    /// <summary>Gets or sets the offered shift.</summary>
    public Guid ShiftAssignmentId { get; set; }

    /// <summary>Gets or sets the shift of the colleague received in exchange.</summary>
    public Guid? TargetShiftAssignmentId { get; set; }

    /// <summary>Gets or sets the status (see <see cref="RosterSwapStatuses"/>).</summary>
    public string Status { get; set; } = RosterSwapStatuses.PendingPeerAcceptance;

    /// <summary>Gets or sets the moment the colleague answered.</summary>
    public DateTime? PeerRespondedAt { get; set; }

    /// <summary>Gets or sets the manager who decided.</summary>
    public Guid? ReviewedByUserId { get; set; }

    /// <summary>Gets or sets the moment the manager decided.</summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection.</summary>
    public string? RejectionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
