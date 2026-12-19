// <copyright file="CreateTrainingCourseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Validates <see cref="CreateTrainingCourseCommand"/>.</summary>
public sealed class CreateTrainingCourseCommandValidator : AbstractValidator<CreateTrainingCourseCommand>
{
    /// <summary>The longest course, in hours.</summary>
    public const decimal MaximumHours = 9999m;

    /// <summary>The highest cost of a participant.</summary>
    public const decimal MaximumCost = 999_999_999_999m;

    /// <summary>The most months a certificate stays valid.</summary>
    public const int MaximumValidityMonths = 1200;

    /// <summary>Initializes a new instance of the <see cref="CreateTrainingCourseCommandValidator"/> class.</summary>
    public CreateTrainingCourseCommandValidator()
    {
        this.Check<CreateTrainingCourseCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "course_code", command.CourseCode, Presence.Required, 60);
            ContractRules.Text(failures, "title", command.Title, Presence.Required, 200);
            ContractRules.Text(failures, "category", command.Category, Presence.Optional, 60);
            ContractRules.Text(failures, "provider", command.Provider, Presence.Optional, 150);
            ContractRules.Amount(failures, "duration_hours", command.DurationHours, Presence.Optional, 0m, MaximumHours);
            ContractRules.Amount(failures, "cost_per_participant", command.CostPerParticipant, Presence.Optional, 0m, MaximumCost);
            TimeRulesValidation.Whole(failures, "validity_months", command.ValidityMonths, Presence.Optional, 1, MaximumValidityMonths);
        });
    }
}
