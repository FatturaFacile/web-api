// <copyright file="AssociationFeeAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Assigns a fee plan or custom fee to a member ("assoc_fee_assignments").
/// </summary>
public sealed class AssociationFeeAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for an active fee assignment.</summary>
    public const string ActiveStatus = "active";

    /// <summary>Status of a cancelled assignment.</summary>
    public const string CancelledStatus = "cancelled";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the optional fee plan identifier.</summary>
    public Guid? FeePlanId { get; set; }

    /// <summary>Gets or sets the payer contact identifier.</summary>
    public Guid PayerContactId { get; set; }

    /// <summary>Gets or sets the optional course identifier.</summary>
    public Guid? CourseId { get; set; }

    /// <summary>Gets or sets the optional membership identifier.</summary>
    public Guid? MembershipId { get; set; }

    /// <summary>Gets or sets the optional family discount identifier.</summary>
    public Guid? FamilyDiscountId { get; set; }

    /// <summary>Gets or sets the fee description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the inclusive start date.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the optional inclusive end date.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the discount amount.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the optional per-attendance charge amount.</summary>
    public decimal? PerAttendanceAmount { get; set; }

    /// <summary>Gets or sets the optional total lessons in a package.</summary>
    public int? LessonsTotal { get; set; }

    /// <summary>Gets or sets the optional remaining lessons in a package.</summary>
    public int? LessonsRemaining { get; set; }

    /// <summary>Gets or sets the status ("active", "cancelled", "completed").</summary>
    public string Status { get; set; } = ActiveStatus;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
