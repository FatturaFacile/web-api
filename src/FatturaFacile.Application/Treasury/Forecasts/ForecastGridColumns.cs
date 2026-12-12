// <copyright file="ForecastGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The columns the scenario and recurring item grids can sort, filter and list the values of.
/// </summary>
public static class ForecastGridColumns
{
    /// <summary>Gets the columns of the scenarios.</summary>
    public static GridColumnMap<ForecastScenario> Scenarios { get; } = new GridColumnMap<ForecastScenario>()
        .Add("id", s => s.Id)
        .Add("code", s => s.Code)
        .Add("name", s => s.Name)
        .Add("description", s => s.Description)
        .Add("collection_delay_days", s => s.CollectionDelayDays)
        .Add("disbursement_acceleration_days", s => s.DisbursementAccelerationDays)
        .Add("sales_growth_factor", s => s.SalesGrowthFactor)
        .Add("is_active", s => s.IsActive);

    /// <summary>Gets the columns of the recurring items.</summary>
    public static GridColumnMap<RecurringCashItem> RecurringItems { get; } = new GridColumnMap<RecurringCashItem>()
        .Add("id", i => i.Id)
        .Add("name", i => i.Name)
        .Add("category", i => i.Category)
        .Add("direction", i => i.Direction)
        .Add("amount", i => i.Amount)
        .Add("currency", i => i.Currency)
        .Add("frequency", i => i.Frequency)
        .Add("next_date", i => i.NextDate)
        .Add("end_date", i => i.EndDate)
        .Add("is_active", i => i.IsActive);
}
