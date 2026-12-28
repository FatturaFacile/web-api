// <copyright file="ListFivePerMilleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Handles <see cref="ListFivePerMilleQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="grid">The grid.</param>
public sealed class ListFivePerMilleQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFivePerMilleAllocation> allocations,
    IGridQuery grid)
    : IRequestHandler<ListFivePerMilleQuery, GridResult<FivePerMilleAllocationDto>>
{
    private static readonly GridColumnMap<AssociationFivePerMilleAllocation> Columns = new GridColumnMap<AssociationFivePerMilleAllocation>()
        .Add("received_on", x => x.ReceivedOn)
        .Add("reference_year", x => x.ReferenceYear)
        .Add("amount", x => x.Amount);

    /// <inheritdoc/>
    public Task<GridResult<FivePerMilleAllocationDto>> Handle(ListFivePerMilleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FivePerMilleAllocationDto>> HandleCoreAsync(ListFivePerMilleQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(
            allocations.Query().OrderByDescending(a => a.ReceivedOn).ThenByDescending(a => a.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(FivePerMilleMapping.ToDto);
    }
}
