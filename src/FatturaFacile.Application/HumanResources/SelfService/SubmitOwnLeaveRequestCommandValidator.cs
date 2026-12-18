// <copyright file="SubmitOwnLeaveRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Validates <see cref="SubmitOwnLeaveRequestCommand"/>.</summary>
public sealed class SubmitOwnLeaveRequestCommandValidator : AbstractValidator<SubmitOwnLeaveRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitOwnLeaveRequestCommandValidator"/> class.</summary>
    public SubmitOwnLeaveRequestCommandValidator()
    {
        this.Check<SubmitOwnLeaveRequestCommand>((command, failures) =>
        {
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
    }
}
