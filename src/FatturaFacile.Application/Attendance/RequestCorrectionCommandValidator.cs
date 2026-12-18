// <copyright file="RequestCorrectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="RequestCorrectionCommand"/>.</summary>
public sealed class RequestCorrectionCommandValidator : AbstractValidator<RequestCorrectionCommand>
{
    private const int MinutesPerDay = 1440;

    /// <summary>Initializes a new instance of the <see cref="RequestCorrectionCommandValidator"/> class.</summary>
    public RequestCorrectionCommandValidator()
    {
        this.Check<RequestCorrectionCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Optional);
            _ = ContractRules.Filled(failures, "work_date", command.WorkDate, Presence.Required);
            ContractRules.OneOf(failures, "requested_event_type", command.RequestedEventType, Presence.Required, AttCorrectionRules.EventTypes);
            var simplified = string.Equals(command.RequestedEventType.Or(fallback: null), AttCorrection.SimplifiedDailyEntry, StringComparison.Ordinal);
            if (simplified)
            {
                ContractRules.WholeNumber(failures, "requested_duration_minutes", command.RequestedDurationMinutes, Presence.Required, 0);
                AttRules.Range(failures, "requested_duration_minutes", command.RequestedDurationMinutes, 0, MinutesPerDay);
            }
            else
            {
                AttCorrectionRules.CheckInstant(failures, "requested_timestamp", command.RequestedTimestamp, required: true);
                ContractRules.WholeNumber(failures, "requested_duration_minutes", command.RequestedDurationMinutes, Presence.Optional, 0);
                AttRules.Range(failures, "requested_duration_minutes", command.RequestedDurationMinutes, 0, MinutesPerDay);
            }

            ContractRules.OneOf(failures, "requested_work_mode", command.RequestedWorkMode, Presence.Required, AttWorkModes.All);
            ContractRules.OneOf(failures, "reason_code", command.ReasonCode, Presence.Required, AttCorrectionReasons.All);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
