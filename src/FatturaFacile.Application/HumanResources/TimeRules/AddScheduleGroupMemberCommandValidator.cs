// <copyright file="AddScheduleGroupMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="AddScheduleGroupMemberCommand"/>.</summary>
public sealed class AddScheduleGroupMemberCommandValidator : AbstractValidator<AddScheduleGroupMemberCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddScheduleGroupMemberCommandValidator"/> class.</summary>
    public AddScheduleGroupMemberCommandValidator()
    {
        this.Check<AddScheduleGroupMemberCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "valid_from", command.ValidFrom, Presence.Required);
            if (command.ValidFrom.Or(fallback: null) is { } from && command.ValidTo.Or(fallback: null) is { } to && to < from)
            {
                ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
            }
        });
    }
}
