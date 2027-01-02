// <copyright file="EnrollCrmAutomationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="EnrollCrmAutomationCommand"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="enroller">The enroller.</param>
/// <param name="subjects">The subjects.</param>
public sealed class EnrollCrmAutomationCommandHandler(
    IRepository<CrmAutomationSequence> sequences,
    CrmAutomationEnroller enroller,
    CrmAutomationSubjects subjects)
    : IRequestHandler<EnrollCrmAutomationCommand, CrmAutomationEnrollmentDto>
{
    /// <inheritdoc/>
    public Task<CrmAutomationEnrollmentDto> Handle(EnrollCrmAutomationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmAutomationEnrollmentDto> HandleCoreAsync(EnrollCrmAutomationCommand request, CancellationToken cancellationToken)
    {
        var sequence = await sequences.GetByIdAsync(request.SequenceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAutomationSequence), request.SequenceId);
        var enrollment = await enroller.EnrollAsync(sequence, request.ContactId, request.LeadId, cancellationToken).ConfigureAwait(false);
        return (await subjects.PresentAsync([enrollment], cancellationToken).ConfigureAwait(false))[0];
    }
}
