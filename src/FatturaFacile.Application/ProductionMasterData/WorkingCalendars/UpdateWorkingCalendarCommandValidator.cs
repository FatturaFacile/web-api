// <copyright file="UpdateWorkingCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Validates a calendar change.</summary>
public sealed class UpdateWorkingCalendarCommandValidator : AbstractValidator<UpdateWorkingCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkingCalendarCommandValidator"/> class.</summary>
    /// <param name="calendars">The calendars.</param>
    public UpdateWorkingCalendarCommandValidator(IRepository<ManufacturingWorkingCalendar> calendars)
    {
        this.Check((command, failures) => WorkingCalendarRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => WorkingCalendarRules.CheckCodeAsync(failures, calendars, command.Code.Value, command.Id, cancellationToken));
    }
}
