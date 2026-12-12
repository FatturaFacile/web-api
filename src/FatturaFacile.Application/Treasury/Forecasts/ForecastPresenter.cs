// <copyright file="ForecastPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Turns the scenarios and the recurring items into their representations.
/// </summary>
public static class ForecastPresenter
{
    /// <summary>Presents a scenario.</summary>
    /// <param name="scenario">The scenario.</param>
    /// <returns>The scenario, as the API shows it.</returns>
    public static ForecastScenarioDto Present(ForecastScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        return new ForecastScenarioDto(
            scenario.Id,
            scenario.Code,
            scenario.Name,
            scenario.Description,
            scenario.CollectionDelayDays,
            scenario.DisbursementAccelerationDays,
            scenario.SalesGrowthFactor,
            scenario.IsActive);
    }

    /// <summary>Presents a recurring item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The item, as the API shows it.</returns>
    public static RecurringCashItemDto Present(RecurringCashItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new RecurringCashItemDto(
            item.Id,
            item.Name,
            item.Category,
            item.Direction,
            item.Amount,
            item.Currency,
            item.Frequency,
            item.NextDate,
            item.EndDate,
            item.IsActive);
    }
}
