// <copyright file="AssignShiftSequenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="AssignShiftSequenceCommand"/>.</summary>
public sealed class AssignShiftSequenceCommandValidator : AbstractValidator<AssignShiftSequenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignShiftSequenceCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The shift reference rules.</param>
    public AssignShiftSequenceCommandValidator(HrReferences hr, ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<AssignShiftSequenceCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "shift_sequence_id", command.ShiftSequenceId, Presence.Required);
            _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
            ShiftValidation.Span(failures, "end_date", command.StartDate, "start_date", command.EndDate);
            ShiftValidation.Whole(failures, "offset_days", command.OffsetDays, 0, ShiftValidation.MaximumOffsetDays);
        });
        this.CheckLookups<AssignShiftSequenceCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await references.SequenceAsync(failures, "shift_sequence_id", command.ShiftSequenceId, cancellationToken).ConfigureAwait(false);
        });
    }
}
