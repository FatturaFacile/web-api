// <copyright file="ExitCrmAutomationEnrollmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="ExitCrmAutomationEnrollmentCommand"/>.</summary>
/// <param name="enrollments">The enrolments.</param>
/// <param name="subjects">The subjects.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExitCrmAutomationEnrollmentCommandHandler(
    IRepository<CrmAutomationEnrollment> enrollments,
    CrmAutomationSubjects subjects,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExitCrmAutomationEnrollmentCommand, CrmAutomationEnrollmentDto>
{
    /// <inheritdoc/>
    public Task<CrmAutomationEnrollmentDto> Handle(ExitCrmAutomationEnrollmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmAutomationEnrollmentDto> HandleCoreAsync(ExitCrmAutomationEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await enrollments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAutomationEnrollment), request.Id);
        if (!string.Equals(enrollment.Status, CrmEnrollmentStatuses.Active, StringComparison.Ordinal))
        {
            throw new FieldRuleViolationException("crm_status_not_allowed", "status", "The current status does not allow this action.");
        }

        enrollment.Status = CrmEnrollmentStatuses.Exited;
        enrollment.ExitReason = "manual";
        enrollment.NextRunAt = null;
        enrollment.FinishedAt = clock.UtcNow;
        enrollments.Update(enrollment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await subjects.PresentAsync([enrollment], cancellationToken).ConfigureAwait(false))[0];
    }
}
