// <copyright file="WorkingCapitalMetric.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The working capital of the tenant at a day, table "working_capital_metrics" (Laravel "WorkingCapitalMetric"): one per tenant and day,
/// recalculated each time it is asked for.
/// </summary>
public sealed class WorkingCapitalMetric : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The largest current or quick ratio stored.</summary>
    public const decimal MaxRatio = 999.999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkingCapitalMetric"/> class.
    /// </summary>
    /// <param name="metricDate">The day of the metric.</param>
    public WorkingCapitalMetric(DateOnly metricDate)
    {
        MetricDate = metricDate;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkingCapitalMetric"/> class for the persistence layer.
    /// </summary>
    private WorkingCapitalMetric()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company the metric is for, if it was asked for one.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the day of the metric.</summary>
    public DateOnly MetricDate { get; }

    /// <summary>Gets the open customer receivables.</summary>
    public decimal AccountsReceivableTotal { get; private set; }

    /// <summary>Gets the open supplier payables.</summary>
    public decimal AccountsPayableTotal { get; private set; }

    /// <summary>Gets the inventory valuation (not derived: always zero).</summary>
    public decimal InventoryValuationTotal { get; private set; }

    /// <summary>Gets the sales of the last 12 months.</summary>
    public decimal Trailing12MRevenue { get; private set; }

    /// <summary>Gets the purchases of the last 12 months.</summary>
    public decimal Trailing12MCogs { get; private set; }

    /// <summary>Gets the days sales outstanding.</summary>
    public decimal DsoDays { get; private set; }

    /// <summary>Gets the days payables outstanding.</summary>
    public decimal DpoDays { get; private set; }

    /// <summary>Gets the days inventory outstanding (not derived: always zero).</summary>
    public decimal DioDays { get; private set; }

    /// <summary>Gets the cash conversion cycle in days.</summary>
    public decimal CashConversionCycleDays { get; private set; }

    /// <summary>Gets the current ratio: the cash and the receivables over the payables.</summary>
    public decimal CurrentRatio { get; private set; }

    /// <summary>Gets the quick ratio: the same as the current ratio, as no inventory is derived.</summary>
    public decimal QuickRatio { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the figures of the metric with the ones calculated.
    /// </summary>
    /// <param name="companyId">The company, if asked for.</param>
    /// <param name="receivables">The open customer receivables.</param>
    /// <param name="payables">The open supplier payables.</param>
    /// <param name="revenue">The sales of the period.</param>
    /// <param name="cogs">The purchases of the period.</param>
    /// <param name="dso">The days sales outstanding.</param>
    /// <param name="dpo">The days payables outstanding.</param>
    /// <param name="cashConversionCycle">The cash conversion cycle in days.</param>
    /// <param name="currentRatio">The current ratio (at most <see cref="MaxRatio"/>).</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public void Recalculate(Guid? companyId, decimal receivables, decimal payables, decimal revenue, decimal cogs, decimal dso, decimal dpo, decimal cashConversionCycle, decimal currentRatio)
    {
        CompanyId = companyId;
        AccountsReceivableTotal = receivables;
        AccountsPayableTotal = payables;
        InventoryValuationTotal = 0m;
        Trailing12MRevenue = revenue;
        Trailing12MCogs = cogs;
        DsoDays = dso;
        DpoDays = dpo;
        DioDays = 0m;
        CashConversionCycleDays = cashConversionCycle;
        CurrentRatio = Math.Min(MaxRatio, currentRatio);
        QuickRatio = CurrentRatio;
    }
}
