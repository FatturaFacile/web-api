// <copyright file="ListIntercompanyNettingRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyNettingRunsQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="runs">The runs.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntercompanyNettingRunsQueryHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyNettingRun> runs,
    IntercompanyNettingPresenter presenter)
    : IRequestHandler<ListIntercompanyNettingRunsQuery, IReadOnlyList<IntercompanyNettingRunDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyNettingRunDto>> Handle(ListIntercompanyNettingRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyNettingRunDto>> HandleCoreAsync(ListIntercompanyNettingRunsQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await runs.ListAsync(r => r.GroupId == group.Id && (request.Status == null || r.Status == request.Status), cancellationToken).ConfigureAwait(false);
        return await presenter.RunsAsync([.. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)], cancellationToken).ConfigureAwait(false);
    }
}
