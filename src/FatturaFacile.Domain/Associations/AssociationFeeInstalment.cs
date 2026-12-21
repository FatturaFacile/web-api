// <copyright file="AssociationFeeInstalment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// An instalment of a fee assignment ("assoc_fee_instalments").
/// </summary>
public sealed class AssociationFeeInstalment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for an unpaid open instalment.</summary>
    public const string OpenStatus = "open";

    /// <summary>Status for a partially paid instalment.</summary>
    public const string PartialStatus = "partial";

    /// <summary>Status for a fully paid instalment.</summary>
    public const string PaidStatus = "paid";

    /// <summary>Status for a cancelled instalment.</summary>
    public const string CancelledStatus = "cancelled";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent fee assignment identifier.</summary>
    public Guid FeeAssignmentId { get; set; }

    /// <summary>Gets or sets the 1-based sequence number.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueOn { get; set; }

    /// <summary>Gets or sets the instalment amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the paid amount.</summary>
    public decimal PaidAmount { get; set; }

    /// <summary>Gets or sets the status ("open", "partial", "paid", "cancelled").</summary>
    public string Status { get; set; } = OpenStatus;

    /// <summary>Gets the remaining unpaid balance.</summary>
    public decimal Outstanding => Math.Max(0m, Amount - PaidAmount);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
