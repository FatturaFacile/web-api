// <copyright file="ControllingBudgetLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>One line of a budget plan: a nature on optional dimensions, spread over twelve months (Laravel "controlling_budget_lines").</summary>
public sealed class ControllingBudgetLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the account code.</summary>
    public string? AccountCode { get; set; }

    /// <summary>Gets or sets the nature: revenue, direct_material, direct_labor, variable_overhead, fixed_overhead or opex.</summary>
    public string NatureType { get; set; } = string.Empty;

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the job.</summary>
    public Guid? JobId { get; set; }

    /// <summary>Gets or sets the product family.</summary>
    public Guid? ProductFamilyId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the country (two letters).</summary>
    public string? CountryCode { get; set; }

    /// <summary>Gets or sets the region.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the sales agent.</summary>
    public Guid? SalesAgentId { get; set; }

    /// <summary>Gets or sets the production department.</summary>
    public Guid? ProductionDepartmentId { get; set; }

    /// <summary>Gets or sets the amount of January.</summary>
    public decimal Month01 { get; set; }

    /// <summary>Gets or sets the amount of February.</summary>
    public decimal Month02 { get; set; }

    /// <summary>Gets or sets the amount of March.</summary>
    public decimal Month03 { get; set; }

    /// <summary>Gets or sets the amount of April.</summary>
    public decimal Month04 { get; set; }

    /// <summary>Gets or sets the amount of May.</summary>
    public decimal Month05 { get; set; }

    /// <summary>Gets or sets the amount of June.</summary>
    public decimal Month06 { get; set; }

    /// <summary>Gets or sets the amount of July.</summary>
    public decimal Month07 { get; set; }

    /// <summary>Gets or sets the amount of August.</summary>
    public decimal Month08 { get; set; }

    /// <summary>Gets or sets the amount of September.</summary>
    public decimal Month09 { get; set; }

    /// <summary>Gets or sets the amount of October.</summary>
    public decimal Month10 { get; set; }

    /// <summary>Gets or sets the amount of November.</summary>
    public decimal Month11 { get; set; }

    /// <summary>Gets or sets the amount of December.</summary>
    public decimal Month12 { get; set; }

    /// <summary>Gets or sets the total of the twelve months.</summary>
    public decimal AnnualTotal { get; set; }

    /// <summary>Gets or sets the planned quantity.</summary>
    public decimal TargetQuantity { get; set; }

    /// <summary>Gets or sets the planned amount.</summary>
    public decimal TargetAmount { get; set; }

    /// <summary>Gets or sets the planned margin percentage.</summary>
    public decimal? TargetMarginPercent { get; set; }

    /// <summary>Gets or sets how an annual total was spread: equal_12, prior_year_seasonality, custom_weights or manual.</summary>
    public string DistributionDriver { get; set; } = "equal_12";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the twelve monthly amounts, January first.</summary>
    /// <returns>The amounts.</returns>
    public IReadOnlyList<decimal> GetMonths() =>
        [Month01, Month02, Month03, Month04, Month05, Month06, Month07, Month08, Month09, Month10, Month11, Month12];

    /// <summary>Sets the twelve monthly amounts and the totals that follow them.</summary>
    /// <param name="months">The amounts, January first.</param>
    /// <exception cref="ArgumentException">There are not twelve amounts.</exception>
    public void SetMonths(IReadOnlyList<decimal> months)
    {
        ArgumentNullException.ThrowIfNull(months);
        if (months.Count != 12)
        {
            throw new ArgumentException("Twelve monthly amounts are required.", nameof(months));
        }

        Month01 = months[0];
        Month02 = months[1];
        Month03 = months[2];
        Month04 = months[3];
        Month05 = months[4];
        Month06 = months[5];
        Month07 = months[6];
        Month08 = months[7];
        Month09 = months[8];
        Month10 = months[9];
        Month11 = months[10];
        Month12 = months[11];
        AnnualTotal = months.Sum();
        TargetAmount = AnnualTotal;
    }
}
