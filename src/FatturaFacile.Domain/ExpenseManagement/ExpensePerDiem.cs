// <copyright file="ExpensePerDiem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A per-diem allowance of an expense report.</summary>
public sealed class ExpensePerDiem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the country (ISO 3166-1 alpha-2).</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the destination (see <see cref="ExpenseDestinationTypes"/>).</summary>
    public string DestinationType { get; set; } = ExpenseDestinationTypes.Domestic;

    /// <summary>Gets or sets the method (see <see cref="ExpenseAllowanceMethods"/>).</summary>
    public string AllowanceMethod { get; set; } = ExpenseAllowanceMethods.FlatRate;

    /// <summary>Gets or sets the start of the trip.</summary>
    public DateTime TripStartAt { get; set; }

    /// <summary>Gets or sets the end of the trip.</summary>
    public DateTime TripEndAt { get; set; }

    /// <summary>Gets or sets the duration in hours.</summary>
    public decimal DurationHours { get; set; }

    /// <summary>Gets or sets the number of allowance days.</summary>
    public decimal DaysCount { get; set; }

    /// <summary>Gets or sets the rate per day.</summary>
    public decimal AllowanceRatePerDay { get; set; }

    /// <summary>Gets or sets the gross allowance.</summary>
    public decimal GrossAllowanceAmount { get; set; }

    /// <summary>Gets or sets the tax-free limit per day.</summary>
    public decimal DailyTaxFreeLimit { get; set; }

    /// <summary>Gets or sets the tax-free part.</summary>
    public decimal TaxFreeAmount { get; set; }

    /// <summary>Gets or sets the part above the tax-free limit.</summary>
    public decimal TaxableExcessAmount { get; set; }

    /// <summary>Gets or sets the reduction for meals and lodging.</summary>
    public decimal MealsLodgingReductions { get; set; }

    /// <summary>Gets or sets a value indicating whether the lodging is reimbursed.</summary>
    public bool LodgingReimbursed { get; set; }

    /// <summary>Gets or sets a value indicating whether the meals are reimbursed.</summary>
    public bool MealsReimbursed { get; set; }

    /// <summary>Gets or sets the warnings as JSON.</summary>
    public string? WarningsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
