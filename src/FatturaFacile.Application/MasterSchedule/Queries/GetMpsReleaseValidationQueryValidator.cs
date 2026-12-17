// <copyright file="GetMpsReleaseValidationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FluentValidation;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Validates <see cref="GetMpsReleaseValidationQuery"/>.</summary>
public sealed class GetMpsReleaseValidationQueryValidator : AbstractValidator<GetMpsReleaseValidationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMpsReleaseValidationQueryValidator"/> class.</summary>
    public GetMpsReleaseValidationQueryValidator()
    {
        _ = RuleFor(q => q.ScheduleIds).Must(MpsIds.Valid).OverridePropertyName("schedule_ids").WithMessage("The schedule ids must be at most 500 distinct identifiers.");
    }
}
