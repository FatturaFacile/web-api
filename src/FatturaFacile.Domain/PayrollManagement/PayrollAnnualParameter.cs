// <copyright file="PayrollAnnualParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>
/// The legal figures of a country and year (contribution rates, ceilings, thresholds) as a JSON object of numbers. A row without
/// company is shared; a company row overrides it (Laravel "payroll_annual_parameters"). The shared rows are seeded with the
/// starting figures; the company enters the ones its payroll applies.
/// </summary>
public sealed class PayrollAnnualParameter : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the country code (CH or IT).</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the figures as a JSON object of numbers by name.</summary>
    public string Parameters { get; set; } = "{}";

    /// <summary>Gets or sets the law or the circular the figures come from.</summary>
    public string? LegalReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
