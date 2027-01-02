// <copyright file="CrmAutomationRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>
/// Runs the due steps of the active enrolments, one step each per run. The exit conditions are checked first; an e-mail
/// goes out only with a marketing consent, otherwise the step is logged as skipped.
/// </summary>
/// <param name="sequences">The sequences.</param>
/// <param name="steps">The steps.</param>
/// <param name="enrollments">The enrolments.</param>
/// <param name="logs">The step log.</param>
/// <param name="leads">The leads.</param>
/// <param name="subjects">The subjects.</param>
/// <param name="preferences">The consent and opt-out rules.</param>
/// <param name="consents">The consent register.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one run, injected.")]
public sealed class CrmAutomationRunner(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationStep> steps,
    IRepository<CrmAutomationEnrollment> enrollments,
    IRepository<CrmAutomationStepLog> logs,
    IRepository<CrmLead> leads,
    CrmAutomationSubjects subjects,
    ContactPreferences preferences,
    CrmConsentService consents,
    ICrmCampaignMailer mailer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Runs the due steps of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many enrolments were handled.</returns>
    public async Task<int> ProcessDueAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var due = (await enrollments.ListAsync(e => e.Status == CrmEnrollmentStatuses.Active && e.NextRunAt <= now, cancellationToken).ConfigureAwait(false))
            .OrderBy(e => e.NextRunAt)
            .Select(e => e.Id)
            .ToList();
        foreach (var id in due)
        {
            if (await enrollments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } enrollment)
            {
                await ProcessAsync(enrollment, cancellationToken).ConfigureAwait(false);
            }
        }

        return due.Count;
    }

    private void Finish(CrmAutomationEnrollment enrollment, string status, string? reason)
    {
        enrollment.Status = status;
        enrollment.ExitReason = reason;
        enrollment.NextRunAt = null;
        enrollment.FinishedAt = clock.UtcNow;
    }

    private async Task<string?> ExitReasonAsync(CrmAutomationSequence sequence, CrmAutomationEnrollment enrollment, CancellationToken cancellationToken)
    {
        var conditions = CrmAutomationConditions.Split(sequence.ExitConditions);
        if (enrollment.LeadId is { } leadId && await leads.GetByIdAsync(leadId, cancellationToken).ConfigureAwait(false) is { } lead)
        {
            if (string.Equals(lead.Status, CrmLeadStatuses.Converted, StringComparison.Ordinal) && conditions.Contains(CrmAutomationExitConditions.LeadConverted, StringComparer.Ordinal))
            {
                return CrmAutomationExitConditions.LeadConverted;
            }

            if (string.Equals(lead.Status, CrmLeadStatuses.Disqualified, StringComparison.Ordinal) && conditions.Contains(CrmAutomationExitConditions.LeadDisqualified, StringComparer.Ordinal))
            {
                return CrmAutomationExitConditions.LeadDisqualified;
            }
        }

        if (conditions.Contains(CrmAutomationExitConditions.ConsentWithdrawn, StringComparer.Ordinal))
        {
            var history = await consents.HistoryAsync(enrollment.ContactId, enrollment.LeadId, cancellationToken).ConfigureAwait(false);
            var state = CrmConsentService.Effective(history).FirstOrDefault(s => string.Equals(s.Channel, "email", StringComparison.Ordinal) && string.Equals(s.Purpose, "marketing", StringComparison.Ordinal));
            if (string.Equals(state?.Status, CrmConsentValues.Withdrawn, StringComparison.Ordinal))
            {
                return CrmAutomationExitConditions.ConsentWithdrawn;
            }
        }

        return null;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing transport is written to the step log; the other enrolments still run.")]
    private async Task<(string Status, string? Message)> ExecuteAsync(CrmAutomationEnrollment enrollment, CrmAutomationStep step, CancellationToken cancellationToken)
    {
        if (!string.Equals(step.StepType, CrmAutomationStepTypes.Email, StringComparison.Ordinal))
        {
            return string.Equals(step.StepType, CrmAutomationStepTypes.Task, StringComparison.Ordinal)
                ? (CrmStepLogStatuses.Executed, step.Subject ?? CrmAutomationLogMessages.OwnerTask)
                : (CrmStepLogStatuses.Waited, null);
        }

        var subject = enrollment.ContactId ?? enrollment.LeadId!.Value;
        var blocks = await preferences
            .BlockReasonsAsync([subject], CommunicationChannelCodes.Email, CampaignPurposes.Marketing, cancellationToken)
            .ConfigureAwait(false);
        if (blocks.ContainsKey(subject))
        {
            return (CrmStepLogStatuses.Skipped, CrmAutomationLogMessages.NoConsent);
        }

        var email = await subjects.EmailAsync(enrollment.ContactId, enrollment.LeadId, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(email))
        {
            return (CrmStepLogStatuses.Skipped, CrmAutomationLogMessages.NoEmail);
        }

        try
        {
            await mailer.SendAsync(email, step.Subject ?? string.Empty, step.Body ?? string.Empty, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return (CrmStepLogStatuses.Failed, CrmAutomationLogMessages.SendFailed);
        }

        return (CrmStepLogStatuses.Sent, email);
    }

    private async Task ProcessAsync(CrmAutomationEnrollment enrollment, CancellationToken cancellationToken)
    {
        var sequence = await sequences.GetByIdAsync(enrollment.SequenceId, cancellationToken).ConfigureAwait(false);
        var reason = sequence is null ? null : await ExitReasonAsync(sequence, enrollment, cancellationToken).ConfigureAwait(false);
        if (reason is not null)
        {
            Finish(enrollment, CrmEnrollmentStatuses.Exited, reason);
        }
        else
        {
            var sequenceId = enrollment.SequenceId;
            var ordered = (await steps.ListAsync(s => s.SequenceId == sequenceId, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Position).ToList();
            var step = sequence is null ? null : ordered.Find(s => s.Position == enrollment.CurrentPosition);
            if (step is null)
            {
                Finish(enrollment, CrmEnrollmentStatuses.Completed, reason: null);
            }
            else
            {
                var (status, message) = await ExecuteAsync(enrollment, step, cancellationToken).ConfigureAwait(false);
                await logs.AddAsync(
                    new CrmAutomationStepLog
                    {
                        EnrollmentId = enrollment.Id,
                        StepId = step.Id,
                        Position = step.Position,
                        StepType = step.StepType,
                        Status = status,
                        Message = message,
                        ExecutedAt = clock.UtcNow,
                    },
                    cancellationToken).ConfigureAwait(false);
                var next = ordered.Find(s => s.Position > step.Position);
                if (next is null)
                {
                    Finish(enrollment, CrmEnrollmentStatuses.Completed, reason: null);
                }
                else
                {
                    enrollment.CurrentPosition = next.Position;
                    enrollment.NextRunAt = clock.UtcNow.AddDays(next.DelayDays);
                }
            }
        }

        enrollments.Update(enrollment);

        // Saved one by one: a later failure must not make the next run write to the same person again.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
