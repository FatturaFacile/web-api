// <copyright file="CreateStaffingNeedCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="CreateStaffingNeedCommand"/>.</summary>
public sealed class CreateStaffingNeedCommandValidator : AbstractValidator<CreateStaffingNeedCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateStaffingNeedCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The shift reference rules.</param>
    public CreateStaffingNeedCommandValidator(HrReferences hr, ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateStaffingNeedCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "department_id", command.DepartmentId, Presence.Required);
            _ = ContractRules.Filled(failures, "shift_type_id", command.ShiftTypeId, Presence.Required);
            ContractRules.OneOf(failures, "day_kind", command.DayKind, Presence.Required, StaffingDayKinds.All);
            if (ContractRules.Filled(failures, "required_count", command.RequiredCount, Presence.Required))
            {
                ShiftValidation.Whole(failures, "required_count", command.RequiredCount, 0, ShiftValidation.MaximumRequiredCount);
            }

            _ = ContractRules.Filled(failures, "valid_from", command.ValidFrom, Presence.Required);
            ShiftValidation.Span(failures, "valid_to", command.ValidFrom, "valid_from", command.ValidTo);
        });
        this.CheckLookups<CreateStaffingNeedCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken).ConfigureAwait(false);
            await references.ShiftTypeAsync(failures, "shift_type_id", command.ShiftTypeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
