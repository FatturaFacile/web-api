// <copyright file="ListReportDefinitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Lists the saved reports the caller may read, newest first.</summary>
/// <param name="definitions">The saved reports.</param>
/// <param name="access">Who may see what.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListReportDefinitionsQueryHandler(
    IRepository<ReportDefinition> definitions,
    ReportDefinitionAccess access,
    IGridQuery gridQuery)
    : IRequestHandler<ListReportDefinitionsQuery, GridResult<ReportDefinitionDto>>
{
    private static readonly GridColumnMap<ReportDefinition> Columns = new GridColumnMap<ReportDefinition>()
        .Add("name", d => d.Name)
        .Add("description", d => d.Description)
        .Add("period_preset", d => d.PeriodPreset)
        .Add("sharing_state", d => d.IsShared ? "shared" : "private");

    /// <inheritdoc/>
    public Task<GridResult<ReportDefinitionDto>> Handle(ListReportDefinitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReportDefinitionDto>> HandleCoreAsync(ListReportDefinitionsQuery request, CancellationToken cancellationToken)
    {
        var userId = access.UserId;
        var ordered = definitions.Query()
            .Where(d => d.IsShared || d.UserId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(access.Map);
    }
}
