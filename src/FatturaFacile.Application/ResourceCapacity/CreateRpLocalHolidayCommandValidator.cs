// <copyright file="CreateRpLocalHolidayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="CreateRpLocalHolidayCommand"/>.</summary>
public sealed class CreateRpLocalHolidayCommandValidator : AbstractValidator<CreateRpLocalHolidayCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRpLocalHolidayCommandValidator"/> class.</summary>
    public CreateRpLocalHolidayCommandValidator()
    {
        this.Check<CreateRpLocalHolidayCommand>((command, failures) =>
        {
            ClmValidation.ExactLength(failures, "country", command.Country, Presence.Required, 2);
            ContractRules.Text(failures, "region_code", command.RegionCode, Presence.Optional, 10);
            ContractRules.Text(failures, "municipality", command.Municipality, Presence.Optional, 120);
            ClmValidation.Whole(failures, "month", command.Month, Presence.Required, 1, 12);
            ClmValidation.Whole(failures, "day", command.Day, Presence.Required, 1, 31);
            ClmValidation.Whole(failures, "year", command.Year, Presence.Optional, 2000, 2100);
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 150);
            ContractRules.Amount(failures, "day_fraction", command.DayFraction, Presence.Optional, 0.1m, 1m);
        });
    }
}
