// <copyright file="ListExportRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The rules of the execution log filters.</summary>
public sealed class ListExportRunsQueryValidator : AbstractValidator<ListExportRunsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListExportRunsQueryValidator"/> class.</summary>
    public ListExportRunsQueryValidator()
    {
        _ = RuleFor(q => q.DesignedReportId)
            .Must(v => v is null || Guid.TryParse(v, out _))
            .OverridePropertyName("designed_report_id")
            .WithMessage("The designed report id field must be a valid UUID.");
        _ = RuleFor(q => q.ScheduleId)
            .Must(v => v is null || Guid.TryParse(v, out _))
            .OverridePropertyName("schedule_id")
            .WithMessage("The schedule id field must be a valid UUID.");
    }
}
