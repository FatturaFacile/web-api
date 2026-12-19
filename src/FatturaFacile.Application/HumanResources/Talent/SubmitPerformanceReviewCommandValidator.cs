// <copyright file="SubmitPerformanceReviewCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Validates <see cref="SubmitPerformanceReviewCommand"/>.</summary>
public sealed class SubmitPerformanceReviewCommandValidator : AbstractValidator<SubmitPerformanceReviewCommand>
{
    /// <summary>The lowest score.</summary>
    public const decimal MinimumScore = 1m;

    /// <summary>The highest score.</summary>
    public const decimal MaximumScore = 5m;

    /// <summary>Initializes a new instance of the <see cref="SubmitPerformanceReviewCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public SubmitPerformanceReviewCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<SubmitPerformanceReviewCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            ContractRules.Text(failures, "review_period", command.ReviewPeriod, Presence.Required, 30);
            ContractRules.Amount(failures, "goals_score", command.GoalsScore, Presence.Required, MinimumScore, MaximumScore);
            ContractRules.Amount(failures, "competencies_score", command.CompetenciesScore, Presence.Required, MinimumScore, MaximumScore);
            ContractRules.OneOf(failures, "review_type", command.ReviewType, Presence.Optional, PerformanceReviewTypes.All);
            ContractRules.Amount(failures, "recommended_salary_increase_percent", command.RecommendedSalaryIncreasePercent, Presence.Optional, 0m, 100m);
            ContractRules.OneOf(failures, "successor_readiness", command.SuccessorReadiness, Presence.Optional, SuccessorReadiness.All);
        });
        this.CheckLookups<SubmitPerformanceReviewCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await hr.EmployeeAsync(failures, "reviewer_employee_id", command.ReviewerEmployeeId, cancellationToken).ConfigureAwait(false);
            await hr.JobGradeAsync(failures, "recommended_job_grade_id", command.RecommendedJobGradeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
