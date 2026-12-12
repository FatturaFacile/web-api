// <copyright file="CashForecast.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A stored cash forecast: the cash of the bank accounts at a day, the weighted flows of the lines over a horizon and the deficit when
/// the closing cash falls below the minimum liquidity, table "cash_forecasts" (Laravel "CashForecast").
/// </summary>
public sealed class CashForecast : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest forecast number.</summary>
    public const int NumberMaxLength = 50;

    /// <summary>The minimum liquidity every forecast is checked against (Laravel fixes it in the generator).</summary>
    public const decimal DefaultMinLiquidityThreshold = 50_000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashForecast"/> class, without flows.
    /// </summary>
    /// <param name="forecastScenarioId">The scenario the forecast belongs to.</param>
    /// <param name="forecastNumber">The number.</param>
    /// <param name="calculationDate">The day the forecast starts on.</param>
    /// <param name="horizonDays">The days the forecast covers.</param>
    /// <param name="openingCashBalance">The cash of the bank accounts on the calculation date.</param>
    /// <param name="minLiquidityThreshold">The minimum liquidity.</param>
    public CashForecast(Guid forecastScenarioId, string forecastNumber, DateOnly calculationDate, int horizonDays, decimal openingCashBalance, decimal minLiquidityThreshold)
    {
        ForecastScenarioId = forecastScenarioId;
        ForecastNumber = CatalogText.Required(forecastNumber, NumberMaxLength, nameof(forecastNumber));
        CalculationDate = calculationDate;
        HorizonDays = horizonDays;
        OpeningCashBalance = openingCashBalance;
        ClosingCashBalance = openingCashBalance;
        MinLiquidityThreshold = minLiquidityThreshold;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashForecast"/> class for the persistence layer.
    /// </summary>
    private CashForecast()
    {
        ForecastNumber = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the scenario the forecast belongs to.
    /// </summary>
    public Guid ForecastScenarioId { get; }

    /// <summary>
    /// Gets the number.
    /// </summary>
    public string ForecastNumber { get; }

    /// <summary>
    /// Gets the day the forecast starts on.
    /// </summary>
    public DateOnly CalculationDate { get; }

    /// <summary>
    /// Gets the days the forecast covers.
    /// </summary>
    public int HorizonDays { get; }

    /// <summary>
    /// Gets the cash of the bank accounts on the calculation date.
    /// </summary>
    public decimal OpeningCashBalance { get; }

    /// <summary>
    /// Gets the weighted inflows of the lines.
    /// </summary>
    public decimal ProjectedInflows { get; private set; }

    /// <summary>
    /// Gets the weighted outflows of the lines.
    /// </summary>
    public decimal ProjectedOutflows { get; private set; }

    /// <summary>
    /// Gets the cash at the end of the horizon.
    /// </summary>
    public decimal ClosingCashBalance { get; private set; }

    /// <summary>
    /// Gets the minimum liquidity.
    /// </summary>
    public decimal MinLiquidityThreshold { get; }

    /// <summary>
    /// Gets a value indicating whether the closing cash falls below the minimum liquidity.
    /// </summary>
    public bool DeficitDetected { get; private set; }

    /// <summary>
    /// Gets the first day the running cash falls below the minimum liquidity, if any.
    /// </summary>
    public DateOnly? DeficitDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the result of an evaluation of the lines.
    /// </summary>
    /// <param name="inflows">The weighted inflows.</param>
    /// <param name="outflows">The weighted outflows.</param>
    /// <param name="closing">The cash at the end of the horizon.</param>
    /// <param name="deficit">Whether the closing cash is below the minimum liquidity.</param>
    /// <param name="deficitDate">The first day the running cash falls below the minimum liquidity, if any.</param>
    public void ApplyEvaluation(decimal inflows, decimal outflows, decimal closing, bool deficit, DateOnly? deficitDate)
    {
        ProjectedInflows = inflows;
        ProjectedOutflows = outflows;
        ClosingCashBalance = closing;
        DeficitDetected = deficit;
        DeficitDate = deficitDate;
    }
}
