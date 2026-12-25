// <copyright file="IntercompanyPeriodRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// An exchange rate fixed by the group for a period end.
/// </summary>
public sealed class IntercompanyPeriodRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the group that last saved the rate.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the converted currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency of the group.</summary>
    public string GroupCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the rate type: closing, average or historical.</summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the period end.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the units of the group currency for one unit of the currency.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
