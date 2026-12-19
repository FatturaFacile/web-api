// <copyright file="HireJobApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="HireJobApplicationCommand"/>.</summary>
public sealed class HireJobApplicationCommandValidator : AbstractValidator<HireJobApplicationCommand>
{
    /// <summary>The highest weekly hours.</summary>
    public const decimal MaximumWeeklyHours = 60m;

    /// <summary>The longest probation period, in months.</summary>
    public const int MaximumProbationMonths = 12;

    /// <summary>Initializes a new instance of the <see cref="HireJobApplicationCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="templates">The onboarding templates.</param>
    public HireJobApplicationCommandValidator(HrReferences hr, IRepository<OnboardingTemplate> templates)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(templates);
        this.Check<HireJobApplicationCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "base_annual_salary", command.BaseAnnualSalary, Presence.Required, 0m, max: null);
            _ = ContractRules.Filled(failures, "hire_date", command.HireDate, Presence.Required);
            ContractRules.Text(failures, "work_email", command.WorkEmail, Presence.Optional, 180);
            if (command.WorkEmail.Or(fallback: null) is { } email && !RecruitingEmail.IsValid(email))
            {
                ContractRules.Add(failures, "work_email", "The work email field must be a valid email address.");
            }

            ContractRules.Text(failures, "employment_type", command.EmploymentType, Presence.Optional, 40);
            ContractRules.Text(failures, "contract_type", command.ContractType, Presence.Optional, 40);
            if (command.WeeklyHours.Or(fallback: null) is { } hours && (hours < 1m || hours > MaximumWeeklyHours))
            {
                ContractRules.Add(failures, "weekly_hours", "The weekly hours field must be between 1 and 60.");
            }

            TimeRulesValidation.Whole(failures, "probation_months", command.ProbationMonths, Presence.Optional, 0, MaximumProbationMonths);
        });
        this.CheckLookups<HireJobApplicationCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken).ConfigureAwait(false);
            await hr.PositionAsync(failures, "position_id", command.PositionId, cancellationToken).ConfigureAwait(false);
            if (command.OnboardingTemplateId.Or(fallback: null) is { } id && !await templates.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "onboarding_template_id", "The selected onboarding template id is invalid.");
            }
        });
    }
}
