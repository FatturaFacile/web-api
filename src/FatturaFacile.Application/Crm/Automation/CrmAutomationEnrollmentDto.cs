// <copyright file="CrmAutomationEnrollmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>An enrolment.</summary>
/// <param name="Id">The id.</param>
/// <param name="SequenceId">The sequence.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="LeadId">The lead.</param>
/// <param name="SubjectName">The name of the contact or lead.</param>
/// <param name="Status">The status.</param>
/// <param name="CurrentPosition">The position of the next step.</param>
/// <param name="NextRunAt">When the next step is due.</param>
/// <param name="ExitReason">Why the enrolment left.</param>
/// <param name="EnrolledAt">When the subject was enrolled.</param>
/// <param name="FinishedAt">When the enrolment ended.</param>
public sealed record CrmAutomationEnrollmentDto(
    Guid Id,
    Guid SequenceId,
    Guid? ContactId,
    Guid? LeadId,
    string? SubjectName,
    string Status,
    int CurrentPosition,
    DateTime? NextRunAt,
    string? ExitReason,
    DateTime EnrolledAt,
    DateTime? FinishedAt)
{
    /// <summary>Builds the answer of an enrolment.</summary>
    /// <param name="enrollment">The enrolment.</param>
    /// <param name="subjectName">The name of the subject.</param>
    /// <returns>The answer.</returns>
    public static CrmAutomationEnrollmentDto From(CrmAutomationEnrollment enrollment, string? subjectName)
    {
        ArgumentNullException.ThrowIfNull(enrollment);
        return new CrmAutomationEnrollmentDto(
            enrollment.Id,
            enrollment.SequenceId,
            enrollment.ContactId,
            enrollment.LeadId,
            subjectName,
            enrollment.Status,
            enrollment.CurrentPosition,
            enrollment.NextRunAt,
            enrollment.ExitReason,
            enrollment.EnrolledAt,
            enrollment.FinishedAt);
    }
}
