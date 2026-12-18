// <copyright file="SubmitLeaveRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="SubmitLeaveRequestCommand"/>.</summary>
public sealed class SubmitLeaveRequestCommandValidator : AbstractValidator<SubmitLeaveRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitLeaveRequestCommandValidator"/> class.</summary>
    /// <param name="references">The reference checks.</param>
    public SubmitLeaveRequestCommandValidator(HrReferences references)
    {
        this.Check<SubmitLeaveRequestCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "leave_type_id", command.LeaveTypeId, Presence.Required);
            _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
            _ = ContractRules.Filled(failures, "end_date", command.EndDate, Presence.Required);
            LeaveValidation.Hours(failures, "total_hours", command.TotalHours, Presence.Required, 0.5m, 2000m);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000);
            ContractRules.Text(failures, "medical_certificate_ref", command.MedicalCertificateRef, Presence.Optional, 120);
            if (command.StartDate.Or(fallback: null) is { } start && command.EndDate.Or(fallback: null) is { } end && end < start)
            {
                ContractRules.Add(failures, "end_date", "The end date field must be a date after or equal to start date.");
            }
        });
        this.CheckLookups<SubmitLeaveRequestCommand>((command, failures, cancellationToken) =>
            references.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken));
    }
}
