// <copyright file="ListDesignedReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Analytics;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Lists designed reports, newest first.</summary>
/// <param name="access">The access rules.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListDesignedReportsQueryHandler(DesignedReportAccess access, IGridQuery gridQuery)
    : IRequestHandler<ListDesignedReportsQuery, GridResult<DesignedReportDto>>
{
    private static readonly GridColumnMap<DesignedReport> Columns = new GridColumnMap<DesignedReport>()
        .Add("name", d => d.Name)
        .Add("description", d => d.Description)
        .Add("dataset", d => d.Dataset)
        .Add("visibility", d => d.Visibility);

    /// <inheritdoc/>
    public Task<GridResult<DesignedReportDto>> Handle(ListDesignedReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DesignedReportDto>> HandleCoreAsync(ListDesignedReportsQuery request, CancellationToken cancellationToken)
    {
        var visible = await access.VisibleAsync(cancellationToken).ConfigureAwait(false);
        var ordered = visible.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(access.Map);
    }
}
