// <copyright file="CreateRpProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="CreateRpProfileCommand"/>.</summary>
public sealed class CreateRpProfileCommandValidator : AbstractValidator<CreateRpProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRpProfileCommandValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    /// <param name="skills">The skills.</param>
    public CreateRpProfileCommandValidator(IRepository<Employee> employees, IRepository<RpSkill> skills)
    {
        this.Check<CreateRpProfileCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "skill_id", command.SkillId, Presence.Required);
            ClmValidation.Whole(failures, "proficiency_level", command.ProficiencyLevel, Presence.Required, 1, 5);
        });
        this.CheckLookups<CreateRpProfileCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.EmployeeId.Or(fallback: null) is { } employeeId && !await employees.AnyAsync(e => e.Id == employeeId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }

            if (command.SkillId.Or(fallback: null) is { } skillId && !await skills.AnyAsync(s => s.Id == skillId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "skill_id", "The selected skill id is invalid.");
            }
        });
    }
}
