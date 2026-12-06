// <copyright file="ListDsarRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="ListDsarRequestsQuery"/>.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDsarRequestsQueryHandler(IRepository<DsarRequest> requests, DsarRequestAssembler assembler, IGridQuery gridQuery)
    : IRequestHandler<ListDsarRequestsQuery, GridResult<DsarRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DsarRequestDto>> Handle(ListDsarRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DsarRequestDto>> HandleCoreAsync(ListDsarRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = requests.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(r => r.Status == request.Status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(r => r.StatutoryDeadlineAt).ThenBy(r => r.Id),
            DsarRequestListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(assembler.Assemble);
    }
}
