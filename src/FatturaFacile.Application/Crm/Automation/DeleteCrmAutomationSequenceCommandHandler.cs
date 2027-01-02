// <copyright file="DeleteCrmAutomationSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="DeleteCrmAutomationSequenceCommand"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="enrollments">The enrolments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmAutomationSequenceCommandHandler(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationEnrollment> enrollments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmAutomationSequenceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmAutomationSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmAutomationSequenceCommand request, CancellationToken cancellationToken)
    {
        var sequence = await sequences.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAutomationSequence), request.Id);
        var id = sequence.Id;
        if (await enrollments.AnyAsync(e => e.SequenceId == id && e.Status == CrmEnrollmentStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_sequence_has_active", "status", "The sequence has active enrolments.");
        }

        sequences.Remove(sequence);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
