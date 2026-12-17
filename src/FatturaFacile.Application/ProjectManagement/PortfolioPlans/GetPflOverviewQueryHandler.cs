// <copyright file="GetPflOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="GetPflOverviewQuery"/>.</summary>
/// <param name="projects">The portfolio projects.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPflOverviewQueryHandler(
    IRepository<PflProject> projects,
    IGridQuery gridQuery,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<GetPflOverviewQuery, PflOverviewResult>
{
    /// <inheritdoc/>
    public Task<PflOverviewResult> Handle(GetPflOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PflKpisDto Kpis(IReadOnlyList<PflProject> all) => new()
    {
        TotalProjects = all.Count,
        ActiveProjects = all.Count(p => string.Equals(p.Status, PflVocabulary.Active, StringComparison.Ordinal)),
        TotalPlannedRevenue = all.Sum(p => p.PlannedRevenue),
        TotalPlannedCost = all.Sum(p => p.PlannedCost),
        TotalActualCost = all.Sum(p => p.ActualCost),
        AveragePercentComplete = all.Count == 0 ? 0m : Math.Round(all.Average(p => p.PercentComplete), 2, MidpointRounding.AwayFromZero),
    };

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<PflProject> Filter(IQueryable<PflProject> query, GetPflOverviewQuery request)
    {
        if (request.Status is { } status)
        {
            query = query.Where(p => p.Status == status);
        }

        if (request.ProjectType is { } type)
        {
            query = query.Where(p => p.ProjectType == type);
        }

        if (request.Search is { } search)
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p => (p.Name + "\n" + p.ProjectCode).ToLower().Contains(term));
        }

        return query;
    }

    private async Task<PflOverviewResult> HandleCoreAsync(GetPflOverviewQuery request, CancellationToken cancellationToken)
    {
        var filtered = Filter(projects.Query().Where(p => !p.IsTemplate), request);
        var ordered = filtered.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PflListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var items = result.Map(mapper.Map<PflProjectDto>);
        if (result.IsValues)
        {
            return new PflOverviewResult(items, Kpis: null);
        }

        var all = await executor.ToListAsync(filtered, cancellationToken).ConfigureAwait(false);
        return new PflOverviewResult(items, Kpis(all));
    }
}
