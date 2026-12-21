// <copyright file="AssociationFeePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Reusable fee tariff plan ("assoc_fee_plans").
/// </summary>
public sealed class AssociationFeePlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Frequency for per-attendance charging.</summary>
    public const string PerAttendanceFrequency = "per_attendance";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the unique plan code within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the plan name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the billing frequency ("once", "monthly", "annual", "package", "per_attendance").</summary>
    public string Frequency { get; set; } = "annual";

    /// <summary>Gets or sets the fee amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the optional number of lessons included in a package plan.</summary>
    public int? LessonsIncluded { get; set; }

    /// <summary>Gets or sets the optional number of instalments.</summary>
    public int? Instalments { get; set; }

    /// <summary>Gets or sets the VAT/tax rate percentage.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the optional revenue account identifier.</summary>
    public Guid? RevenueAccountId { get; set; }

    /// <summary>Gets or sets a value indicating whether the plan is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
