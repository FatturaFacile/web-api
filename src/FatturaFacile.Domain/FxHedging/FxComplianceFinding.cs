// <copyright file="FxComplianceFinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// The audit trail of a compliance check (ESTV safe harbour): the rates compared, the hidden distribution base, the withholding tax at risk and
/// whether the operation was blocked. The Laravel table "fxh_compliance_findings"; the rows are written by the cash pool slices.
/// </summary>
public sealed class FxComplianceFinding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the type of the subject.</summary>
    public string SubjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets the rule that was checked.</summary>
    public string Rule { get; set; } = FxFindingRules.EstvSafeHarbour;

    /// <summary>Gets or sets the verdict, one of <see cref="FxSafeHarbourStatuses"/>.</summary>
    public string Status { get; set; } = FxSafeHarbourStatuses.Breach;

    /// <summary>Gets or sets the rate that was applied, in percent.</summary>
    public decimal? AppliedRate { get; set; }

    /// <summary>Gets or sets the safe harbour rate, in percent.</summary>
    public decimal? ReferenceRate { get; set; }

    /// <summary>Gets or sets the distance from the safe harbour rate.</summary>
    public decimal? Delta { get; set; }

    /// <summary>Gets or sets the base of the hidden distribution.</summary>
    public decimal HiddenDistributionBase { get; set; }

    /// <summary>Gets or sets the withholding tax at risk.</summary>
    public decimal WithholdingTaxAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether the operation was blocked.</summary>
    public bool Blocked { get; set; }

    /// <summary>Gets or sets the details as JSON.</summary>
    public string? Detail { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
