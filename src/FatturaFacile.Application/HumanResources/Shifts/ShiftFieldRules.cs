// <copyright file="ShiftFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The rules of the values of a shift, shared by the create and the update validators.</summary>
public static class ShiftFieldRules
{
    /// <summary>Checks the values of a shift.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    public static void Check(ICollection<ValidationFailure> failures, ShiftFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        _ = ContractRules.Filled(failures, "employee_id", fields.EmployeeId, Presence.Required);
        _ = ContractRules.Filled(failures, "shift_type_id", fields.ShiftTypeId, Presence.Required);
        _ = ContractRules.Filled(failures, "work_date", fields.WorkDate, Presence.Required);
        ContractRules.Text(failures, "note", fields.Note, Presence.Optional, 1000);
    }
}
