// <copyright file="ListPpeInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="ListPpeInspectionsQuery"/>.
/// </summary>
/// <param name="lookup">Finds the item.</param>
/// <param name="inspections">The inspections.</param>
public sealed class ListPpeInspectionsQueryHandler(PpeLookup lookup, IRepository<PpeInspectionLog> inspections)
    : IRequestHandler<ListPpeInspectionsQuery, IReadOnlyList<PpeInspectionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PpeInspectionDto>> Handle(ListPpeInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.PpeId, cancellationToken);
    }

    private async Task<IReadOnlyList<PpeInspectionDto>> HandleCoreAsync(Guid ppeId, CancellationToken cancellationToken)
    {
        var asset = await lookup.RequireAsync(ppeId, cancellationToken).ConfigureAwait(false);
        var rows = await inspections.ListAsync(i => i.PpeAssetId == asset.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(i => i.InspectedOn).ThenByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id).Select(PpeInspectionDto.From)];
    }
}
