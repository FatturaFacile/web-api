// <copyright file="PreviewRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Drivers;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Validates <see cref="PreviewRunCommand"/> (Laravel "RunRequest").</summary>
public sealed class PreviewRunCommandValidator : AbstractValidator<PreviewRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewRunCommandValidator"/> class.</summary>
    /// <param name="schedules">The database checks of the schedules.</param>
    public PreviewRunCommandValidator(ScheduleLookups schedules)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "schedule_id", command.ScheduleId, Presence.Required);
            if (string.IsNullOrEmpty(command.PeriodKey.Value))
            {
                ContractRules.Add(failures, "period_key", "The period key field is required.");
            }
            else if (!DriverValueRules.IsPeriod(command.PeriodKey.Value))
            {
                ContractRules.Add(failures, "period_key", "The period key field format is invalid.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ScheduleId.Value is { } schedule && !await schedules.ScheduleExistsAsync(schedule, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "schedule_id", "The selected schedule id is invalid.");
            }
        });
    }
}
