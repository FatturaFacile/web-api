// <copyright file="DismissCrmDuplicateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="DismissCrmDuplicateCommand"/>.</summary>
/// <param name="candidates">The candidates.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DismissCrmDuplicateCommandHandler(
    IRepository<CrmLeadDuplicateCandidate> candidates,
    CrmDuplicatePresenter presenter,
    CrmLeadAudit audit,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DismissCrmDuplicateCommand, CrmDuplicateCandidateDto>
{
    /// <inheritdoc/>
    public Task<CrmDuplicateCandidateDto> Handle(DismissCrmDuplicateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmDuplicateCandidateDto> HandleCoreAsync(DismissCrmDuplicateCommand request, CancellationToken cancellationToken)
    {
        var candidate = await candidates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadDuplicateCandidate), request.Id);
        if (!string.Equals(candidate.Status, "pending", StringComparison.Ordinal))
        {
            throw new ConflictException("crm_duplicate_resolved", "The duplicate has already been resolved.");
        }

        candidate.Status = "dismissed";
        candidate.ResolvedBy = references.ActorId;
        candidate.ResolvedAt = clock.UtcNow;
        candidates.Update(candidate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("LEAD_DUPLICATE_DISMISSED", nameof(CrmLeadDuplicateCandidate), candidate.Id, details: null, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([candidate], cancellationToken).ConfigureAwait(false))[0];
    }
}
