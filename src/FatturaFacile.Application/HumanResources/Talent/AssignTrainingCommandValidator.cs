// <copyright file="AssignTrainingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Validates <see cref="AssignTrainingCommand"/>.</summary>
public sealed class AssignTrainingCommandValidator : AbstractValidator<AssignTrainingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignTrainingCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="courses">The training courses.</param>
    public AssignTrainingCommandValidator(HrReferences hr, IRepository<TrainingCourse> courses)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(courses);
        this.Check<AssignTrainingCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "course_id", command.CourseId, Presence.Required);
            ContractRules.Amount(failures, "override_cost", command.OverrideCost, Presence.Optional, 0m, CreateTrainingCourseCommandValidator.MaximumCost);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 1000);
        });
        this.CheckLookups<AssignTrainingCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            if (command.CourseId.Or(fallback: null) is { } courseId && !await courses.AnyAsync(x => x.Id == courseId && x.IsActive, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "course_id", "The selected course id is invalid.");
            }
        });
    }
}
