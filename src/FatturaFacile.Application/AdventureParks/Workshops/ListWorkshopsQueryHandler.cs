// <copyright file="ListWorkshopsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Handles <see cref="ListWorkshopsQuery"/>.
/// </summary>
/// <param name="catalogue">The catalogue.</param>
public sealed class ListWorkshopsQueryHandler(WorkshopCatalogue catalogue) : IRequestHandler<ListWorkshopsQuery, IReadOnlyList<WorkshopDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<WorkshopDto>> Handle(ListWorkshopsQuery request, CancellationToken cancellationToken)
    {
        var rows = await catalogue.AllAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(WorkshopDto.From)];
    }
}
