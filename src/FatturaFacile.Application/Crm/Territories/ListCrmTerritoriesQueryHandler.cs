// <copyright file="ListCrmTerritoriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="ListCrmTerritoriesQuery"/>.</summary>
/// <param name="territories">The territories.</param>
public sealed class ListCrmTerritoriesQueryHandler(IRepository<CrmSalesTerritory> territories)
    : IRequestHandler<ListCrmTerritoriesQuery, IReadOnlyList<CrmTerritoryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmTerritoryDto>> Handle(ListCrmTerritoriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmTerritoryDto>> HandleCoreAsync(ListCrmTerritoriesQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = await territories.ListAsync(t => id == null || t.Id == id, cancellationToken).ConfigureAwait(false);
        return id is { } key && found.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmSalesTerritory), key)
            : [.. found.OrderBy(t => t.Priority).ThenBy(t => t.Code, StringComparer.OrdinalIgnoreCase).Select(CrmTerritoryDto.From)];
    }
}
