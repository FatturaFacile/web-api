// <copyright file="PreviewCronQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The rules of a cron preview.</summary>
public sealed class PreviewCronQueryValidator : AbstractValidator<PreviewCronQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewCronQueryValidator"/> class.</summary>
    public PreviewCronQueryValidator()
    {
        _ = RuleFor(q => q.CronExpression)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(100)
            .Must(v => CronSchedule.Parse(v) is not null)
            .OverridePropertyName("cron_expression")
            .WithMessage("The cron expression is not valid.");
        _ = RuleFor(q => q.Timezone)
            .Must(v => v is null || ScheduleTimes.Zone(v) is not null)
            .OverridePropertyName("timezone")
            .WithMessage("The selected timezone is invalid.");
    }
}
