// <copyright file="ListDisposalProposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListDisposalProposalsQuery"/>.</summary>
/// <param name="proposals">The proposals.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListDisposalProposalsQueryHandler(IRepository<PreservationDisposalProposal> proposals, DisposalPresenter presenter)
    : IRequestHandler<ListDisposalProposalsQuery, IReadOnlyList<DisposalProposalDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DisposalProposalDto>> Handle(ListDisposalProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DisposalProposalDto>> HandleCoreAsync(ListDisposalProposalsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var rows = await proposals.ListAsync(p => status == null || p.Status == status, cancellationToken).ConfigureAwait(false);
        return await presenter.ProposalsAsync([.. rows.OrderByDescending(p => p.ProposedAt).ThenBy(p => p.Id)], cancellationToken).ConfigureAwait(false);
    }
}
