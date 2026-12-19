// <copyright file="RecordExitInterviewCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Validates <see cref="RecordExitInterviewCommand"/>.</summary>
public sealed class RecordExitInterviewCommandValidator : AbstractValidator<RecordExitInterviewCommand>
{
    /// <summary>The longest feedback.</summary>
    public const int MaximumFeedback = 10_000;

    /// <summary>Initializes a new instance of the <see cref="RecordExitInterviewCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public RecordExitInterviewCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<RecordExitInterviewCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "conducted_on", command.ConductedOn, Presence.Required);
            ContractRules.OneOf(failures, "reason_code", command.ReasonCode, Presence.Required, ExitReasonCodes.All);
            TimeRulesValidation.Whole(failures, "satisfaction_rating", command.SatisfactionRating, Presence.Optional, 1, 5);
            ContractRules.Text(failures, "feedback", command.Feedback, Presence.Optional, MaximumFeedback);
        });
        this.CheckLookups<RecordExitInterviewCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await hr.EmployeeAsync(failures, "interviewer_employee_id", command.InterviewerEmployeeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
