// <copyright file="ListFundMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="ListFundMovementsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="movements">The movements.</param>
/// <param name="ledger">The fund ledger.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListFundMovementsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFundMovement> movements,
    FundLedger ledger,
    IGridQuery grid)
    : IRequestHandler<ListFundMovementsQuery, GridResult<FundMovementDto>>
{
    private static readonly GridColumnMap<AssociationFundMovement> Columns = new GridColumnMap<AssociationFundMovement>()
        .Add("moved_on", x => x.MovedOn)
        .Add("direction", x => x.Direction)
        .Add("amount", x => x.Amount)
        .Add("description", x => x.Description)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<FundMovementDto>> Handle(ListFundMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FundMovementDto>> HandleCoreAsync(ListFundMovementsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var fund = await ledger.RequireAsync(request.FundId, cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(
            movements.Query().Where(m => m.FundProjectId == fund.Id).OrderByDescending(m => m.MovedOn).ThenByDescending(m => m.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(FundMovementDto.From);
    }
}
