// <copyright file="AssociationEventRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A ticket of an event for a person of the registry.</summary>
public sealed class AssociationEventRegistration : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>The ticket holds a place.</summary>
    public const string ConfirmedStatus = "confirmed";

    /// <summary>Status of a registration on the waiting list.</summary>
    public const string WaitlistedStatus = "waitlisted";

    /// <summary>Status of a cancelled registration.</summary>
    public const string CancelledStatus = "cancelled";

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the event.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the ticket type.</summary>
    public Guid TicketTypeId { get; set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ConfirmedStatus;

    /// <summary>Gets or sets the place in the waiting list.</summary>
    public int? WaitlistPosition { get; set; }

    /// <summary>Gets or sets the code checked at the entrance.</summary>
    public string TicketCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the fee assignment that charges the ticket.</summary>
    public Guid? FeeAssignmentId { get; set; }

    /// <summary>Gets or sets when the ticket was used (UTC).</summary>
    public DateTime? CheckedInAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
