// <copyright file="RecordOwnClockEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="RecordOwnClockEventCommand"/>.</summary>
public sealed class RecordOwnClockEventCommandValidator : AbstractValidator<RecordOwnClockEventCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordOwnClockEventCommandValidator"/> class.</summary>
    public RecordOwnClockEventCommandValidator()
    {
        this.Check<RecordOwnClockEventCommand>((command, failures) =>
        {
            TimeValidation.Kind(failures, command.EventType, Presence.Required, command.Source, Presence.Optional);
            TimeValidation.Details(failures, command.Note, command.WorkLocation, command.WorkLocationNote);
            ContractRules.Amount(failures, "gps_lat", command.GpsLat, Presence.Optional, -90m, 90m);
            ContractRules.Amount(failures, "gps_lng", command.GpsLng, Presence.Optional, -180m, 180m);
        });
    }
}
