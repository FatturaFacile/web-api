// <copyright file="ListDashboardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the dashboards the caller owns, was given or that are open to the company.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="presenter">Builds the DTOs.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDashboardsQueryHandler(
    IRepository<BiDashboard> dashboards,
    BiAccess access,
    DashboardPresenter presenter,
    IGridQuery gridQuery)
    : IRequestHandler<ListDashboardsQuery, GridResult<DashboardDto>>
{
    private static readonly GridColumnMap<BiDashboard> Columns = new GridColumnMap<BiDashboard>()
        .Add("name", d => d.Name)
        .Add("description", d => d.Description)
        .Add("visibility", d => d.Visibility);

    /// <inheritdoc/>
    public Task<GridResult<DashboardDto>> Handle(ListDashboardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "Translated to SQL: StringComparison cannot be.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER.")]
    private async Task<GridResult<DashboardDto>> HandleCoreAsync(ListDashboardsQuery request, CancellationToken cancellationToken)
    {
        var source = access.Visible(dashboards.Query(), BiVocabulary.DashboardResource);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim().ToLowerInvariant();
            source = source.Where(d => d.Name.ToLower().Contains(needle));
        }

        var ordered = source.OrderBy(d => d.Name).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync(result.Page?.Items ?? [], cancellationToken).ConfigureAwait(false);
        var byId = presented.ToDictionary(d => d.Id);
        return result.Map(d => byId[d.Id]);
    }
}
