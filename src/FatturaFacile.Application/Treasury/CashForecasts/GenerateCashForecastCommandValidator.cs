// <copyright file="GenerateCashForecastCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Validates <see cref="GenerateCashForecastCommand"/>, worded like the Laravel "GenerateForecastRequest".
/// </summary>
public sealed class GenerateCashForecastCommandValidator : AbstractValidator<GenerateCashForecastCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateCashForecastCommandValidator"/> class.
    /// </summary>
    public GenerateCashForecastCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "scenario_code", command.ScenarioCode, Presence.Optional, ForecastScenario.CodeMaxLength);
            var hasHorizon = ContractRules.Filled(failures, "horizon_days", command.HorizonDays, Presence.Optional);
            if (hasHorizon && !CashForecastHorizons.All.Contains(command.HorizonDays.Value!.Value))
            {
                ContractRules.Add(failures, "horizon_days", "The selected horizon days is invalid.");
            }

            _ = ContractRules.Filled(failures, "calculation_date", command.CalculationDate, Presence.Optional);
        });
    }
}
