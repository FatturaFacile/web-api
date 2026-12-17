// <copyright file="AssignTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Validates <see cref="AssignTaskCommand"/>.</summary>
public sealed class AssignTaskCommandValidator : AbstractValidator<AssignTaskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignTaskCommandValidator"/> class.</summary>
    public AssignTaskCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "user_id", command.UserId, Presence.Required);
            ContractRules.Amount(failures, "allocated_hours", command.AllocatedHours, Presence.Required, 0m, 99_999m);
            ContractRules.Text(failures, "role_description", command.RoleDescription, Presence.Optional, 100);
        });
    }
}
