// <copyright file="AssignSuccessorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="AssignSuccessorCommand"/>.</summary>
public sealed class AssignSuccessorCommandValidator : AbstractValidator<AssignSuccessorCommand>
{
    private static readonly string[] ReadinessLevels = ["ready_now", "ready_1_2_years", "developing"];

    /// <summary>Initializes a new instance of the <see cref="AssignSuccessorCommandValidator"/> class.</summary>
    /// <param name="references">The reference checks.</param>
    public AssignSuccessorCommandValidator(HrReferences references)
    {
        this.Check<AssignSuccessorCommand>((command, failures) =>
        {
            if (command.SuccessorEmployeeId.Or(fallback: null) is null)
            {
                ContractRules.Add(failures, "successor_employee_id", "The successor employee id field is required.");
            }

            ContractRules.OneOf(failures, "readiness_level", command.ReadinessLevel, Presence.Optional, ReadinessLevels);
        });
        this.CheckLookups<AssignSuccessorCommand>((command, failures, cancellationToken) =>
            references.EmployeeAsync(failures, "successor_employee_id", command.SuccessorEmployeeId, cancellationToken));
    }
}
