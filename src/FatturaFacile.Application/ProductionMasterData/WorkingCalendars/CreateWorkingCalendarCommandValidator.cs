// <copyright file="CreateWorkingCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Validates a new calendar.</summary>
public sealed class CreateWorkingCalendarCommandValidator : AbstractValidator<CreateWorkingCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkingCalendarCommandValidator"/> class.</summary>
    /// <param name="calendars">The calendars.</param>
    public CreateWorkingCalendarCommandValidator(IRepository<ManufacturingWorkingCalendar> calendars)
    {
        this.Check((command, failures) => WorkingCalendarRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => WorkingCalendarRules.CheckCodeAsync(failures, calendars, command.Code.Value, id: null, cancellationToken));
    }
}
