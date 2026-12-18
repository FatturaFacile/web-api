// <copyright file="UpdateRpProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="UpdateRpProfileCommand"/>.</summary>
public sealed class UpdateRpProfileCommandValidator : AbstractValidator<UpdateRpProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRpProfileCommandValidator"/> class.</summary>
    public UpdateRpProfileCommandValidator()
    {
        this.Check<UpdateRpProfileCommand>((command, failures) =>
        {
            if (command.EmployeeId.HasValue)
            {
                ContractRules.Add(failures, "employee_id", "The employee id field is prohibited.");
            }

            if (command.SkillId.HasValue)
            {
                ContractRules.Add(failures, "skill_id", "The skill id field is prohibited.");
            }

            ClmValidation.Whole(failures, "proficiency_level", command.ProficiencyLevel, Presence.Required, 1, 5);
        });
    }
}
