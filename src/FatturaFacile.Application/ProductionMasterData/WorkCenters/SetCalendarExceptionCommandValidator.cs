// <copyright file="SetCalendarExceptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Validates a dated exception.</summary>
public sealed class SetCalendarExceptionCommandValidator : AbstractValidator<SetCalendarExceptionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetCalendarExceptionCommandValidator"/> class.</summary>
    public SetCalendarExceptionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "calendar_date", command.CalendarDate, Presence.Required);
            ContractRules.Amount(failures, "available_hours", command.AvailableHours, Presence.Required, 0m, 24m);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 255);
        });
    }
}
