// <copyright file="EnasarcoAnnualLimit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// ENASARCO rate, annual minimum and commission ceiling of a year (Laravel table "enasarco_annual_limits"). Rows
/// without a tenant are shared defaults; a tenant row of the same year overrides them.
/// </summary>
/// <param name="year">The year.</param>
/// <param name="rate">The rate in percent.</param>
/// <param name="annualMinimum">The annual minimum contribution.</param>
/// <param name="annualMaximumCommission">The annual commission ceiling.</param>
public sealed class EnasarcoAnnualLimit(int year, decimal rate, decimal annualMinimum, decimal annualMaximumCommission) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the rate.</summary>
    public decimal Rate { get; } = rate;

    /// <summary>Gets the annual minimum contribution.</summary>
    public decimal AnnualMinimum { get; } = annualMinimum;

    /// <summary>Gets the annual commission ceiling.</summary>
    public decimal AnnualMaximumCommission { get; } = annualMaximumCommission;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
