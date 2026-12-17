// <copyright file="SetWorkCenterCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Validates a weekly calendar.</summary>
public sealed class SetWorkCenterCalendarCommandValidator : AbstractValidator<SetWorkCenterCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetWorkCenterCalendarCommandValidator"/> class.</summary>
    public SetWorkCenterCalendarCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Days.Value is not { Count: > 0 and <= 7 } days)
            {
                ContractRules.Add(failures, "days", "The days field must contain between 1 and 7 items.");
                return;
            }

            for (var index = 0; index < days.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"days.{index}.");
                MasterDataRules.Range(failures, prefix + "weekday", days[index].Weekday, Presence.Required, 1, 7);
                ContractRules.Amount(failures, prefix + "available_hours", days[index].AvailableHours, Presence.Required, 0m, 24m);
            }

            if (days.Select(d => d.Weekday.Value).ToHashSet().Count != days.Count)
            {
                MasterDataRules.Invalid(failures, "days");
            }
        });
    }
}
