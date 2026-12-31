// <copyright file="ListFundsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="ListFundsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="funds">The funds.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListFundsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFundProject> funds,
    IGridQuery grid)
    : IRequestHandler<ListFundsQuery, GridResult<FundDto>>
{
    private static readonly GridColumnMap<AssociationFundProject> Columns = new GridColumnMap<AssociationFundProject>()
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("fund_type", x => x.FundType)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<FundDto>> Handle(ListFundsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FundDto>> HandleCoreAsync(ListFundsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(
            funds.Query().OrderBy(f => f.Code).ThenBy(f => f.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(FundDto.From);
    }
}
