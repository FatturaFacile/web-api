// <copyright file="CreateTimeBadgeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="CreateTimeBadgeCommand"/>.</summary>
public sealed class CreateTimeBadgeCommandValidator : AbstractValidator<CreateTimeBadgeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTimeBadgeCommandValidator"/> class.</summary>
    public CreateTimeBadgeCommandValidator()
    {
        this.Check<CreateTimeBadgeCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            ContractRules.Text(failures, "badge_code", command.BadgeCode, Presence.Required, 120);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.RequiredWhenSent);
        });
    }
}
