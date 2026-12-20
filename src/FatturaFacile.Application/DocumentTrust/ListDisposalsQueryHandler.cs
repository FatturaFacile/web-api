// <copyright file="ListDisposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListDisposalsQuery"/>.</summary>
/// <param name="disposals">The disposals.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListDisposalsQueryHandler(IRepository<PreservationDisposal> disposals, DisposalPresenter presenter)
    : IRequestHandler<ListDisposalsQuery, IReadOnlyList<DisposalDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DisposalDto>> Handle(ListDisposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DisposalDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await disposals.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.ExecutedAt).ThenBy(d => d.Id).Select(presenter.Disposal)];
    }
}
