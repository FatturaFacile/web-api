// <copyright file="CreateForecastScenarioCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Validates <see cref="CreateForecastScenarioCommand"/>, worded like the Laravel "StoreForecastScenarioRequest".
/// </summary>
public sealed class CreateForecastScenarioCommandValidator : AbstractValidator<CreateForecastScenarioCommand>
{
    /// <summary>The most days a flow can be moved by.</summary>
    public const int MaxShiftDays = 365;

    /// <summary>The largest growth factor.</summary>
    public const decimal MaxGrowthFactor = 5m;

    /// <summary>The decimals of the growth factor.</summary>
    public const int GrowthFactorDecimals = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateForecastScenarioCommandValidator"/> class.
    /// </summary>
    /// <param name="scenarios">The scenarios.</param>
    public CreateForecastScenarioCommandValidator(IRepository<ForecastScenario> scenarios)
    {
        ArgumentNullException.ThrowIfNull(scenarios);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, ForecastScenario.CodeMaxLength);
            if (command.Code.Value is { Length: > 0 } code && !ForecastPatterns.IsScenarioCode(code))
            {
                ContractRules.Add(failures, "code", "The code field format is invalid.");
            }

            ContractRules.Text(failures, "name", command.Name, Presence.Required, ForecastScenario.NameMaxLength);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, ForecastScenario.DescriptionMaxLength);
            TreasuryRules.IntegerBetween(failures, "collection_delay_days", command.CollectionDelayDays, Presence.RequiredWhenSent, -MaxShiftDays, MaxShiftDays);
            TreasuryRules.IntegerBetween(failures, "disbursement_acceleration_days", command.DisbursementAccelerationDays, Presence.RequiredWhenSent, -MaxShiftDays, MaxShiftDays);
            ContractRules.Amount(failures, "sales_growth_factor", command.SalesGrowthFactor, Presence.RequiredWhenSent, 0m, MaxGrowthFactor);
            TreasuryRules.MaxDecimals(failures, "sales_growth_factor", command.SalesGrowthFactor, GrowthFactorDecimals);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Code.Value is { Length: > 0 } code && await scenarios.AnyAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }
        });
    }
}
