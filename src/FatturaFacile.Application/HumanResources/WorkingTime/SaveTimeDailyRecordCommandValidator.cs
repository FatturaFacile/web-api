// <copyright file="SaveTimeDailyRecordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="SaveTimeDailyRecordCommand"/>.</summary>
public sealed class SaveTimeDailyRecordCommandValidator : AbstractValidator<SaveTimeDailyRecordCommand>
{
    private const int MinutesInDay = 1440;

    /// <summary>Initializes a new instance of the <see cref="SaveTimeDailyRecordCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public SaveTimeDailyRecordCommandValidator(TimeProvider clock)
    {
        this.Check<SaveTimeDailyRecordCommand>((command, failures) =>
        {
            if (ContractRules.Filled(failures, "date", command.Date, Presence.Required) && command.Date.Value!.Value > DateOnly.FromDateTime(TimeClock.ToLocal(clock.GetUtcNow().UtcDateTime).DateTime))
            {
                ContractRules.Add(failures, "date", "Future days cannot be recorded.");
            }

            if (ContractRules.Filled(failures, "worked_minutes", command.WorkedMinutes, Presence.Required)
                && command.WorkedMinutes.Value!.Value is < 0 or > MinutesInDay)
            {
                ContractRules.Add(failures, "worked_minutes", $"The worked minutes field must be between 0 and {MinutesInDay}.");
            }

            var start = TimeValidation.Instant(failures, "start_time", command.StartTime, Presence.Optional, clock, refuseFuture: false);
            var end = TimeValidation.Instant(failures, "end_time", command.EndTime, Presence.Optional, clock, refuseFuture: false);
            if (start is { } from && end is { } to && to <= from)
            {
                ContractRules.Add(failures, "end_time", "The end must follow the start.");
            }

            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 1000);
            ContractRules.OneOf(failures, "work_location", command.WorkLocation, Presence.Optional, WorkLocations.All);
            ContractRules.Text(failures, "work_location_note", command.WorkLocationNote, Presence.Optional, 255);
            TimeValidation.CheckReason(failures, command.Reason, Presence.Optional);
        });
    }
}
