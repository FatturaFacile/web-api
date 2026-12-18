// <copyright file="ListCostLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="ListCostLedgerQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="ledger">The ledger lines.</param>
/// <param name="gridQuery">The grid runner.</param>
public sealed class ListCostLedgerQueryHandler(ProjectBook projects, IRepository<PrjCostLedgerEntry> ledger, IGridQuery gridQuery)
    : IRequestHandler<ListCostLedgerQuery, GridResult<CostLedgerEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CostLedgerEntryDto>> Handle(ListCostLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CostLedgerEntryDto>> HandleCoreAsync(ListCostLedgerQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = ledger.Query().Where(l => l.ProjectId == project.Id).OrderByDescending(l => l.PostingDate);
        var result = await gridQuery.ExecuteAsync(query, FinancialListing.Ledger, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(CostLedgerEntryDto.From);
    }
}
