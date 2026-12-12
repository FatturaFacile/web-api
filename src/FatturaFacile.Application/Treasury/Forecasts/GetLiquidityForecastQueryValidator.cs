// <copyright file="GetLiquidityForecastQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.BankAccounts;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Validates <see cref="GetLiquidityForecastQuery"/>, worded like the Laravel request validation.
/// </summary>
public sealed class GetLiquidityForecastQueryValidator : AbstractValidator<GetLiquidityForecastQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetLiquidityForecastQueryValidator"/> class.
    /// </summary>
    public GetLiquidityForecastQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.HorizonDays))
            {
                if (!int.TryParse(query.HorizonDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var horizon))
                {
                    ContractRules.Add(failures, "horizon_days", "The horizon days field must be an integer.");
                }
                else if (horizon is < 1 or > GetLiquidityForecastQuery.MaxHorizonDays)
                {
                    ContractRules.Add(failures, "horizon_days", $"The horizon days field must be between 1 and {GetLiquidityForecastQuery.MaxHorizonDays.ToString(CultureInfo.InvariantCulture)}.");
                }
            }

            if (query.Scenarios.Count > GetLiquidityForecastQuery.MaxScenarios)
            {
                ContractRules.Add(failures, "scenarios", $"The scenarios field must not have more than {GetLiquidityForecastQuery.MaxScenarios.ToString(CultureInfo.InvariantCulture)} items.");
            }

            for (var index = 0; index < query.Scenarios.Count; index++)
            {
                if (query.Scenarios[index].Length > GetLiquidityForecastQuery.MaxScenarioCodeLength)
                {
                    var key = "scenarios." + index.ToString(CultureInfo.InvariantCulture);
                    ContractRules.Add(failures, key, $"The scenarios.{index.ToString(CultureInfo.InvariantCulture)} field must not be greater than {GetLiquidityForecastQuery.MaxScenarioCodeLength.ToString(CultureInfo.InvariantCulture)} characters.");
                }
            }

            if (!string.IsNullOrEmpty(query.Currency) && !BankAccountPatterns.IsCurrency(query.Currency))
            {
                ContractRules.Add(failures, "currency", query.Currency.Length == 3 ? "The currency field must only contain letters." : "The currency field must be 3 characters.");
            }

            if (!string.IsNullOrEmpty(query.MinimumBalance))
            {
                if (!decimal.TryParse(query.MinimumBalance, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var minimum))
                {
                    ContractRules.Add(failures, "minimum_balance", "The minimum balance field must be a number.");
                }
                else if (decimal.Round(minimum, 2, MidpointRounding.AwayFromZero) != minimum)
                {
                    ContractRules.Add(failures, "minimum_balance", "The minimum balance field must have 0-2 decimal places.");
                }
            }
        });
    }
}
