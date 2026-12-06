// <copyright file="ListAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="ListAlertsQuery"/>.
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAlertsQueryHandler(IRepository<Alert> alerts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListAlertsQuery, GridResult<AlertDto>>
{
    /// <inheritdoc/>
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public Task<GridResult<AlertDto>> Handle(ListAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = alerts.Query();

        var search = request.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var needle = search.ToLowerInvariant();
            query = query.Where(a => a.Title.ToLower().Contains(needle) || (a.Message != null && a.Message.ToLower().Contains(needle)));
        }

        if (!string.IsNullOrEmpty(request.Severity))
        {
            query = query.Where(a => a.Severity == request.Severity);
        }

        var grid = request.Grid with { PerPage = AlertListing.ResolvePerPage(request.PerPage) };
        return gridQuery.ExecuteAsync(
            query.OrderByDescending(a => a.CreatedAt),
            AlertListing.Columns,
            grid,
            rows => rows.ProjectTo<AlertDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
