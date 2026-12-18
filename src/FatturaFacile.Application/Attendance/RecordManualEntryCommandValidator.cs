// <copyright file="RecordManualEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="RecordManualEntryCommand"/>.</summary>
public sealed class RecordManualEntryCommandValidator : AbstractValidator<RecordManualEntryCommand>
{
    private const int MinReason = 5;

    /// <summary>Initializes a new instance of the <see cref="RecordManualEntryCommandValidator"/> class.</summary>
    public RecordManualEntryCommandValidator()
    {
        this.Check<RecordManualEntryCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            ContractRules.OneOf(failures, "event_type", command.EventType, Presence.Required, AttPunchKinds.All);
            AttCorrectionRules.CheckInstant(failures, "occurred_at", command.OccurredAt, required: true);
            ContractRules.OneOf(failures, "work_mode", command.WorkMode, Presence.Optional, AttWorkModes.All);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            if (command.Reason.Or(fallback: null)?.Trim() is { Length: > 0 and < MinReason })
            {
                ContractRules.Add(failures, "reason", "The reason field must be at least 5 characters.");
            }
        });
    }
}
