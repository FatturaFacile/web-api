// <copyright file="ListOaiApiLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiApiLogsQuery"/>.</summary>
/// <param name="logs">The call log.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiApiLogsQueryHandler(IRepository<OaiApiLog> logs, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiApiLogsQuery, GridResult<OaiApiLogDto>>
{
    private static readonly GridColumnMap<OaiApiLog> Columns = new GridColumnMap<OaiApiLog>()
        .Add("id", l => l.Id)
        .Add("method", l => l.Method)
        .Add("path", l => l.Path)
        .Add("status_code", l => l.StatusCode)
        .Add("success", l => l.Success)
        .Add("duration_ms", l => l.DurationMs)
        .Add("created_at", l => l.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiApiLogDto>> Handle(ListOaiApiLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "The comparison is translated to SQL.")]
    private async Task<GridResult<OaiApiLogDto>> HandleCoreAsync(ListOaiApiLogsQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = logs.Query().Where(l => l.CompanyId == company);
        if (request.Success is { } success)
        {
            source = source.Where(l => l.Success == success);
        }

        if (request.Method is { } method)
        {
            var upper = method.ToUpperInvariant();
            source = source.Where(l => l.Method == upper);
        }

        if (request.Path is { } path)
        {
            var lower = path.ToLowerInvariant();
            source = source.Where(l => l.Path.ToLower().Contains(lower));
        }

        var result = await grid.ExecuteAsync(source.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiApiLogDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiApiLogDto>([.. page.Items.Select(mapper.Map<OaiApiLogDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
