// <copyright file="CrmBoardPlacement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Keeps the order of the deals inside a board column.</summary>
/// <param name="opportunities">The opportunities.</param>
public sealed class CrmBoardPlacement(IRepository<CrmOpportunity> opportunities)
{
    /// <summary>Returns the position after the last deal of a stage.</summary>
    /// <param name="stageId">The stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    public async Task<int> NextAsync(Guid stageId, CancellationToken cancellationToken)
    {
        var column = await opportunities.ListAsync(o => o.StageId == stageId, cancellationToken).ConfigureAwait(false);
        return column.Count == 0 ? 1 : column.Max(o => o.BoardPosition) + 1;
    }

    /// <summary>Puts a deal at a position of its stage and renumbers the others; saved by the caller.</summary>
    /// <param name="deal">The tracked deal.</param>
    /// <param name="position">The position from zero, or null for the end.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PlaceAsync(CrmOpportunity deal, int? position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return PlaceCoreAsync(deal, position, cancellationToken);
    }

    private async Task PlaceCoreAsync(CrmOpportunity deal, int? position, CancellationToken cancellationToken)
    {
        var stageId = deal.StageId;
        var id = deal.Id;
        var column = (await opportunities.ListAsync(o => o.StageId == stageId && o.Id != id, cancellationToken).ConfigureAwait(false))
            .OrderBy(o => o.BoardPosition)
            .ThenBy(o => o.CreatedAt)
            .ToList();
        var index = Math.Clamp(position ?? column.Count, 0, column.Count);
        column.Insert(index, deal);
        for (var i = 0; i < column.Count; i++)
        {
            if (ReferenceEquals(column[i], deal))
            {
                deal.BoardPosition = i;
            }
            else if (column[i].BoardPosition != i)
            {
                column[i].BoardPosition = i;
                opportunities.Update(column[i]);
            }
        }
    }
}
