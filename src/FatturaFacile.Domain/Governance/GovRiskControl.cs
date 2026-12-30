// <copyright file="GovRiskControl.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>Links a risk to a control that mitigates it (table "gov_risk_controls").</summary>
public sealed class GovRiskControl : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the risk.</summary>
    public Guid RiskId { get; set; }

    /// <summary>Gets or sets the control.</summary>
    public Guid ControlId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
