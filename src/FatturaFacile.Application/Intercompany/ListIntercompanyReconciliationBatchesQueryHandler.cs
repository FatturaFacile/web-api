// <copyright file="ListIntercompanyReconciliationBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyReconciliationBatchesQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="batches">The batches.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntercompanyReconciliationBatchesQueryHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyReconciliationBatch> batches,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<ListIntercompanyReconciliationBatchesQuery, IReadOnlyList<IntercompanyReconciliationBatchDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyReconciliationBatchDto>> Handle(ListIntercompanyReconciliationBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyReconciliationBatchDto>> HandleCoreAsync(ListIntercompanyReconciliationBatchesQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await batches.ListAsync(b => b.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.BatchesAsync([.. rows.OrderByDescending(b => b.AsOfDate).ThenByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id)], cancellationToken).ConfigureAwait(false);
    }
}
