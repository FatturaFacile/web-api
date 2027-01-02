// <copyright file="ListCrmAutomationEnrollmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="ListCrmAutomationEnrollmentsQuery"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="enrollments">The enrolments.</param>
/// <param name="subjects">The subjects.</param>
public sealed class ListCrmAutomationEnrollmentsQueryHandler(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationEnrollment> enrollments,
    CrmAutomationSubjects subjects)
    : IRequestHandler<ListCrmAutomationEnrollmentsQuery, IReadOnlyList<CrmAutomationEnrollmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmAutomationEnrollmentDto>> Handle(ListCrmAutomationEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmAutomationEnrollmentDto>> HandleCoreAsync(ListCrmAutomationEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var id = request.SequenceId;
        if (!await sequences.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmAutomationSequence), id);
        }

        var rows = await enrollments.ListAsync(e => e.SequenceId == id, cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(e => string.IsNullOrEmpty(request.Status) || string.Equals(e.Status, request.Status, StringComparison.Ordinal))
            .OrderByDescending(e => e.EnrolledAt)
            .ThenByDescending(e => e.Id)
            .ToList();
        return await subjects.PresentAsync(wanted, cancellationToken).ConfigureAwait(false);
    }
}
