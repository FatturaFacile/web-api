// <copyright file="ReopenF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Drops the refused flow and reopens the delegation.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReopenF24CommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, IUnitOfWork unitOfWork) : IRequestHandler<ReopenF24Command, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(ReopenF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(ReopenF24Command request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(delegation.Status, F24DelegationStatuses.Rejected, StringComparison.Ordinal))
        {
            throw F24Errors.NotRejected();
        }

        delegation.Status = F24DelegationStatuses.Draft;
        delegation.ExportFormat = null;
        delegation.FileName = null;
        delegation.FileContent = null;
        delegation.FileHash = null;
        delegation.EntratelFileName = null;
        delegation.EntratelContent = null;
        delegation.EntratelHash = null;
        delegation.GeneratedAt = null;
        delegation.ExportedAt = null;
        delegation.SubmittedAt = null;
        delegation.SubmissionReference = null;
        delegation.ValidatedAt = null;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
