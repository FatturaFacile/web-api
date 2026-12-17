// <copyright file="ReleaseMpsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FluentValidation;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Validates <see cref="ReleaseMpsCommand"/>.</summary>
public sealed class ReleaseMpsCommandValidator : AbstractValidator<ReleaseMpsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReleaseMpsCommandValidator"/> class.</summary>
    public ReleaseMpsCommandValidator()
    {
        _ = RuleFor(c => c.ScheduleIds).Must(MpsIds.Valid).OverridePropertyName("schedule_ids").WithMessage("The schedule ids must be at most 500 distinct identifiers.");
    }
}
