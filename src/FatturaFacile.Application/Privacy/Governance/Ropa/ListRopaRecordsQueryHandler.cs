// <copyright file="ListRopaRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Handles <see cref="ListRopaRecordsQuery"/>. The cross-border filter is applied to the whole result before paging
/// (Laravel filters the page after paging).
/// </summary>
/// <param name="records">The activity repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRopaRecordsQueryHandler(IRepository<RopaRecord> records, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRopaRecordsQuery, GridResult<RopaRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RopaRecordDto>> Handle(ListRopaRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Truthy(string value) => string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    private async Task<GridResult<RopaRecordDto>> HandleCoreAsync(ListRopaRecordsQuery request, CancellationToken cancellationToken)
    {
        var query = records.Query();
        if (!string.IsNullOrWhiteSpace(request.LegalBasis))
        {
            query = query.Where(r => r.LegalBasis == request.LegalBasis);
        }

        if (!string.IsNullOrWhiteSpace(request.CrossBorder))
        {
            var wanted = Truthy(request.CrossBorder);
            query = query.Where(r => r.HasCrossBorderTransfers == wanted);
        }

        if (!string.IsNullOrWhiteSpace(request.IsActive))
        {
            var wanted = Truthy(request.IsActive);
            query = query.Where(r => r.IsActive == wanted);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(r => r.ActivityCode).ThenBy(r => r.Id), RopaListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RopaRecordDto>);
    }
}
