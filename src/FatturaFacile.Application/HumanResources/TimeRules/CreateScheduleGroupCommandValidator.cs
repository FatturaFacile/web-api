// <copyright file="CreateScheduleGroupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="CreateScheduleGroupCommand"/>.</summary>
public sealed class CreateScheduleGroupCommandValidator : AbstractValidator<CreateScheduleGroupCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateScheduleGroupCommandValidator"/> class.</summary>
    public CreateScheduleGroupCommandValidator()
    {
        this.Check<CreateScheduleGroupCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 120);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.RequiredWhenSent);
        });
    }
}
