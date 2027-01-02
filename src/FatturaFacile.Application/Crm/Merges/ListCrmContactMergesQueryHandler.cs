// <copyright file="ListCrmContactMergesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Handles <see cref="ListCrmContactMergesQuery"/>.</summary>
/// <param name="merges">The merges.</param>
/// <param name="contacts">The contacts, to name the survivors.</param>
/// <param name="grid">The grid.</param>
public sealed class ListCrmContactMergesQueryHandler(IRepository<CrmContactMerge> merges, IRepository<Contact> contacts, IGridQuery grid)
    : IRequestHandler<ListCrmContactMergesQuery, GridResult<CrmContactMergeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmContactMergeDto>> Handle(ListCrmContactMergesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmContactMergeDto>> HandleCoreAsync(ListCrmContactMergesQuery request, CancellationToken cancellationToken)
    {
        var ordered = merges.Query().OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id);
        var columns = new GridColumnMap<CrmContactMerge>().Add("created_at", m => m.CreatedAt);
        var page = await grid.ExecuteAsync(ordered, columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<Guid> ids = page.Page is { } current ? [.. current.Items.Select(m => m.SurvivorContactId).Distinct()] : [];
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        return page.Map(m => CrmContactMergeDto.From(m) with { SurvivorName = names.GetValueOrDefault(m.SurvivorContactId) });
    }
}
