// <copyright file="ListCustomsMasterDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="ListCustomsMasterDataQuery"/>: by code, the row of the company before the generic one.</summary>
/// <param name="records">The code tables.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsMasterDataQueryHandler(IRepository<CustomsMasterRecord> records, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCustomsMasterDataQuery, GridResult<CustomsMasterRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsMasterRecordDto>> Handle(ListCustomsMasterDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1067, S1449 // Translated to SQL: the database folds the case.
    private static IQueryable<CustomsMasterRecord> ApplySearch(IQueryable<CustomsMasterRecord> query, string search)
    {
        var needle = search.ToLower();
        return query.Where(r => r.Code.ToLower().StartsWith(needle)
            || (r.NameDe != null && r.NameDe.ToLower().Contains(needle))
            || (r.NameFr != null && r.NameFr.ToLower().Contains(needle))
            || (r.NameIt != null && r.NameIt.ToLower().Contains(needle))
            || (r.NameEn != null && r.NameEn.ToLower().Contains(needle)));
    }
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1067, S1449

    private async Task<GridResult<CustomsMasterRecordDto>> HandleCoreAsync(ListCustomsMasterDataQuery request, CancellationToken cancellationToken)
    {
        if (!CustomsMasterDataTypes.All.Contains(request.DataType, StringComparer.Ordinal))
        {
            throw CustomsErrors.MasterTypeNotFound();
        }

        var type = request.DataType;
        var query = records.Query().Where(r => r.DataType == type);
        var search = request.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            query = ApplySearch(query, search);
        }

        if (request.ValidOn is { } day)
        {
            query = query
                .Where(r => r.IsActive)
                .Where(r => r.ValidFrom == null || r.ValidFrom <= day)
                .Where(r => r.ValidTo == null || r.ValidTo >= day);
        }

        var ordered = query.OrderBy(r => r.Code).ThenBy(r => r.TenantId == null).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.MasterData, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CustomsMasterRecordDto>);
    }
}
