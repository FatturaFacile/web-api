// <copyright file="AutoLevelMrpRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Checks the levelling settings.</summary>
public sealed class AutoLevelMrpRunCommandValidator : AbstractValidator<AutoLevelMrpRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AutoLevelMrpRunCommandValidator"/> class.</summary>
    public AutoLevelMrpRunCommandValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.SchedulingDirection is not null && !MrpVocabulary.Directions.Contains(request.SchedulingDirection, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("scheduling_direction", "The selected scheduling direction is invalid."));
            }
        });
    }
}
