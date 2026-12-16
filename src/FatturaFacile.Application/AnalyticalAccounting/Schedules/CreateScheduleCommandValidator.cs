// <copyright file="CreateScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Validates <see cref="CreateScheduleCommand"/>.</summary>
public sealed class CreateScheduleCommandValidator : AbstractValidator<CreateScheduleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateScheduleCommandValidator"/> class.</summary>
    /// <param name="schedules">The database checks of the schedules.</param>
    /// <param name="centers">The database checks of the centers.</param>
    public CreateScheduleCommandValidator(ScheduleLookups schedules, CenterLookups centers)
    {
        this.Check((command, failures) => ScheduleRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => ScheduleRules.CheckLookupsAsync(failures, command, exceptId: null, schedules, centers, cancellationToken));
    }
}
