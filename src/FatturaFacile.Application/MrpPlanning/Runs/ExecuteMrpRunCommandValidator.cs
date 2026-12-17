// <copyright file="ExecuteMrpRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Checks the run settings.</summary>
public sealed class ExecuteMrpRunCommandValidator : AbstractValidator<ExecuteMrpRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteMrpRunCommandValidator"/> class.</summary>
    public ExecuteMrpRunCommandValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.PlanningHorizonDays is null or < 1 or > 730)
            {
                failures.Add(new ValidationFailure("planning_horizon_days", "The planning horizon days must be between 1 and 730."));
            }

            if (request.RunMode is not null && !MrpVocabulary.RunModes.Contains(request.RunMode, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("run_mode", "The selected run mode is invalid."));
            }

            if (request.CapacitySchedulingMode is not null && !MrpVocabulary.CapacityModes.Contains(request.CapacitySchedulingMode, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("capacity_scheduling_mode", "The selected capacity scheduling mode is invalid."));
            }

            if (request.SchedulingDirection is not null && !MrpVocabulary.Directions.Contains(request.SchedulingDirection, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("scheduling_direction", "The selected scheduling direction is invalid."));
            }
        });
    }
}
