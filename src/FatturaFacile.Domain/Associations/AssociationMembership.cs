// <copyright file="AssociationMembership.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A member's membership for an associative year ("assoc_memberships").
/// </summary>
public sealed class AssociationMembership : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for an active membership.</summary>
    public const string ActiveStatus = "active";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the associative year identifier.</summary>
    public Guid YearId { get; set; }

    /// <summary>Gets or sets the membership type identifier.</summary>
    public Guid MembershipTypeId { get; set; }

    /// <summary>Gets or sets the status ("pending", "active", "rejected", "ceased").</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets the issued card number.</summary>
    public string? CardNumber { get; set; }

    /// <summary>Gets or sets the sequential card number.</summary>
    public long? CardSequence { get; set; }

    /// <summary>Gets or sets the card issue date.</summary>
    public DateOnly? IssuedOn { get; set; }

    /// <summary>Gets or sets the inclusive validity start date.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the inclusive validity end date.</summary>
    public DateOnly ValidTo { get; set; }

    /// <summary>Gets or sets the previous membership identifier when renewed.</summary>
    public Guid? RenewedFromId { get; set; }

    /// <summary>Gets or sets the cessation date.</summary>
    public DateOnly? CeasedOn { get; set; }

    /// <summary>Gets or sets the status reason.</summary>
    public string? StatusReason { get; set; }

    /// <summary>
    /// Determines whether this membership is active on the given date.
    /// </summary>
    /// <param name="today">The reference date.</param>
    /// <returns><see langword="true"/> when active and within validity dates.</returns>
    public bool IsCurrentOn(DateOnly today) =>
        string.Equals(Status, ActiveStatus, StringComparison.Ordinal)
        && ValidFrom <= today
        && ValidTo >= today;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
