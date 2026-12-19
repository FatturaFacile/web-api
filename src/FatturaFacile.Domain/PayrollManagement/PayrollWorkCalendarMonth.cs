// <copyright file="PayrollWorkCalendarMonth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The hours planned for a month of a construction agreement.</summary>
public sealed class PayrollWorkCalendarMonth : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code of the collective agreement.</summary>
    public string AgreementCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the planned hours.</summary>
    public decimal PlannedHours { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
