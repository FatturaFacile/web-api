// <copyright file="GenerateCashForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Generates and stores a cash forecast for a scenario, a horizon and a calculation date.
/// </summary>
public sealed record GenerateCashForecastCommand : ICommand<CashForecastDto>, ITransactionalRequest
{
    /// <summary>Gets the code of the scenario, "BASELINE" when left out; a code that does not exist yet creates the baseline of the tenant.</summary>
    public Optional<string?> ScenarioCode { get; init; }

    /// <summary>Gets the days the forecast covers: 30, 60, 90, 180 or 360, 90 when left out.</summary>
    public Optional<int?> HorizonDays { get; init; }

    /// <summary>Gets the day the forecast starts on, today when left out.</summary>
    public Optional<DateOnly?> CalculationDate { get; init; }
}
