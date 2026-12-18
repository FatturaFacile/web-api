// <copyright file="ListShiftSequencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="ListShiftSequencesQuery"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListShiftSequencesQueryHandler(IRepository<ShiftSequence> sequences, IRepository<ShiftSequenceAssignment> assignments, IGridQuery gridQuery)
    : IRequestHandler<ListShiftSequencesQuery, GridResult<ShiftSequenceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ShiftSequenceDto>> Handle(ListShiftSequencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ShiftSequenceDto>> HandleCoreAsync(ListShiftSequencesQuery request, CancellationToken cancellationToken)
    {
        var query = sequences.Query().OrderBy(x => x.Name).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, ShiftListing.Sequences, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(x => x.Id).ToList() ?? [];
        IReadOnlyList<ShiftSequenceAssignment> found = [];
        if (ids.Count > 0)
        {
            found = await assignments.ListAsync(x => ids.Contains(x.ShiftSequenceId), cancellationToken).ConfigureAwait(false);
        }

        var bySequence = found.ToLookup(x => x.ShiftSequenceId);
        return result.Map(sequence => ShiftViews.SequenceOf(sequence, bySequence[sequence.Id]));
    }
}
