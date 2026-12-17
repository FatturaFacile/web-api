// <copyright file="ScheduleCapaVerificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Validates <see cref="ScheduleCapaVerificationCommand"/>.</summary>
public sealed class ScheduleCapaVerificationCommandValidator : AbstractValidator<ScheduleCapaVerificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScheduleCapaVerificationCommandValidator"/> class.</summary>
    public ScheduleCapaVerificationCommandValidator()
    {
            this.Check((command, failures) =>
            {
                if (command.EffectivenessCheckDueDate.Value is null && command.VerificationDelayDays.Value is null)
                {
                    ContractRules.Add(failures, "effectiveness_check_due_date", "The effectiveness check due date field is required when verification delay days is not present.");
                }

                ClmValidation.Whole(failures, "verification_delay_days", command.VerificationDelayDays, Presence.Optional, 1, CapaRules.MaxDelayDays);
                ContractRules.Text(failures, "verification_criteria", command.VerificationCriteria, Presence.Optional, 4000);
            });
    }
}
