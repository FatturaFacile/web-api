// <copyright file="GetMrpGanttQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Checks the Gantt window.</summary>
public sealed class GetMrpGanttQueryValidator : AbstractValidator<GetMrpGanttQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMrpGanttQueryValidator"/> class.</summary>
    public GetMrpGanttQueryValidator()
    {
        this.Check((request, failures) =>
        {
            var hasFrom = DateOnly.TryParseExact(request.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from);
            var hasTo = DateOnly.TryParseExact(request.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to);
            if (!hasFrom)
            {
                failures.Add(new ValidationFailure("from", "The from field must be a date."));
            }

            if (!hasTo || (hasFrom && (to < from || to.DayNumber - from.DayNumber > 366)))
            {
                failures.Add(new ValidationFailure("to", "The to field must be a date after from, at most 366 days later."));
            }

            if (request.WorkCenterIds.Count > 100 || request.WorkCenterIds.Any(id => !Guid.TryParse(id, out _)))
            {
                failures.Add(new ValidationFailure("work_center_ids", "The work center ids are invalid."));
            }
        });
    }
}
