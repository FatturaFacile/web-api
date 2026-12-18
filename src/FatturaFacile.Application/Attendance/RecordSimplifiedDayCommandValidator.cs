// <copyright file="RecordSimplifiedDayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="RecordSimplifiedDayCommand"/>.</summary>
public sealed class RecordSimplifiedDayCommandValidator : AbstractValidator<RecordSimplifiedDayCommand>
{
    private const int MinutesPerDay = 1440;

    /// <summary>Initializes a new instance of the <see cref="RecordSimplifiedDayCommandValidator"/> class.</summary>
    public RecordSimplifiedDayCommandValidator()
    {
        this.Check<RecordSimplifiedDayCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "work_date", command.WorkDate, Presence.Required);
            ContractRules.WholeNumber(failures, "duration_minutes", command.DurationMinutes, Presence.Required, 0);
            if (command.DurationMinutes.Or(fallback: null) > MinutesPerDay)
            {
                ContractRules.Add(failures, "duration_minutes", "The duration minutes field must not be greater than 1440.");
            }

            ContractRules.OneOf(failures, "work_mode", command.WorkMode, Presence.Required, AttWorkModes.All);
            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, AttChannels.Employee);
        });
    }
}
