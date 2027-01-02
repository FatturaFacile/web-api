// <copyright file="CrmAutomationEnroller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Segments;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Enrols contacts and leads in sequences, by hand or from a trigger.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="steps">The steps.</param>
/// <param name="enrollments">The enrolments.</param>
/// <param name="segments">The segments.</param>
/// <param name="evaluator">The segment evaluator.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="leads">The leads.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Constructor injection of the records an enrolment is checked against.")]
public sealed class CrmAutomationEnroller(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationStep> steps,
    IRepository<CrmAutomationEnrollment> enrollments,
    IRepository<CrmSegment> segments,
    CrmSegmentEvaluator evaluator,
    IRepository<Contact> contacts,
    IRepository<CrmLead> leads,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Enrols a subject; the first step is due after its delay.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="leadId">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The enrolment.</returns>
    /// <exception cref="FieldRuleViolationException">The subject cannot be enrolled.</exception>
    public Task<CrmAutomationEnrollment> EnrollAsync(CrmAutomationSequence sequence, Guid? contactId, Guid? leadId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        return EnrollCoreAsync(sequence, contactId, leadId, cancellationToken);
    }

    /// <summary>
    /// Enrols a new or qualified subject in every active sequence with the trigger. A sequence that does not apply is
    /// skipped: the operation that raised the trigger never fails because of it.
    /// </summary>
    /// <param name="trigger">The trigger.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="leadId">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many enrolments were created.</returns>
    public async Task<int> EnrollFromTriggerAsync(string trigger, Guid? contactId, Guid? leadId, CancellationToken cancellationToken)
    {
        var entity = contactId is null ? CrmSegmentEntities.Leads : CrmSegmentEntities.Contacts;
        var matching = await sequences.ListAsync(s => s.TriggerType == trigger && s.Entity == entity && s.IsActive, cancellationToken).ConfigureAwait(false);
        var count = 0;
        foreach (var sequence in matching)
        {
            try
            {
                _ = await EnrollCoreAsync(sequence, contactId, leadId, cancellationToken).ConfigureAwait(false);
                count++;
            }
            catch (FieldRuleViolationException)
            {
                // Not applicable: the subject stays out of this sequence.
            }
        }

        return count;
    }

    private static FieldRuleViolationException Refused(string code, string field, string message) => new(code, field, message);

    private async Task<CrmAutomationEnrollment> EnrollCoreAsync(CrmAutomationSequence target, Guid? contactId, Guid? leadId, CancellationToken cancellationToken)
    {
        if ((contactId is null) == (leadId is null))
        {
            throw Refused("crm_enroll_one_subject", "contact_id", "Enrol exactly one contact or one lead.");
        }

        if (!target.IsActive)
        {
            throw Refused("crm_sequence_inactive", "sequence", "The sequence is not active.");
        }

        var forLeads = string.Equals(target.Entity, CrmSegmentEntities.Leads, StringComparison.Ordinal);
        if (forLeads != (leadId is not null))
        {
            throw Refused("crm_sequence_wrong_entity", forLeads ? "lead_id" : "contact_id", "The sequence enrols another kind of subject.");
        }

        var known = contactId is { } contact
            ? await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false)
            : await leads.AnyAsync(l => l.Id == leadId, cancellationToken).ConfigureAwait(false);
        if (!known)
        {
            throw Refused("crm_unknown_reference", forLeads ? "lead_id" : "contact_id", "The selected record does not exist.");
        }

        var id = target.Id;
        var first = (await steps.ListAsync(s => s.SequenceId == id, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Position).FirstOrDefault()
            ?? throw Refused("crm_sequence_empty", "sequence", "The sequence has no steps.");
        if (target.SegmentId is { } segmentId)
        {
            var segment = await segments.GetByIdAsync(segmentId, cancellationToken).ConfigureAwait(false);
            var members = segment is null ? [] : await evaluator.MemberIdsAsync(segment, cancellationToken).ConfigureAwait(false);
            if (!members.Contains(contactId ?? leadId!.Value))
            {
                throw Refused("crm_subject_not_in_segment", forLeads ? "lead_id" : "contact_id", "The subject is not in the segment of the sequence.");
            }
        }

        if (await enrollments.AnyAsync(e => e.SequenceId == id && e.Status == CrmEnrollmentStatuses.Active && e.ContactId == contactId && e.LeadId == leadId, cancellationToken).ConfigureAwait(false))
        {
            throw Refused("crm_already_enrolled", forLeads ? "lead_id" : "contact_id", "The subject is already enrolled in this sequence.");
        }

        var now = clock.UtcNow;
        var enrollment = new CrmAutomationEnrollment
        {
            SequenceId = id,
            ContactId = contactId,
            LeadId = leadId,
            CurrentPosition = first.Position,
            NextRunAt = now.AddDays(first.DelayDays),
            EnrolledAt = now,
        };
        await enrollments.AddAsync(enrollment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return enrollment;
    }
}
