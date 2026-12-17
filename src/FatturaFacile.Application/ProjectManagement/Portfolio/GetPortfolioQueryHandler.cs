// <copyright file="GetPortfolioQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>Handles <see cref="GetPortfolioQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="contacts">The customers.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPortfolioQueryHandler(
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IQueryExecutor executor,
    TimeProvider clock) : IRequestHandler<GetPortfolioQuery, PortfolioResult>
{
    private static readonly string[] DoneStatuses = [PrjVocabulary.Completed, PrjVocabulary.Closed, PrjVocabulary.Cancelled];

    /// <inheritdoc/>
    public Task<PortfolioResult> Handle(GetPortfolioQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PortfolioItemDto Item(PrjProject project, IReadOnlyList<PrjWbsNode> roots, string? customer) => new()
    {
        Id = project.Id,
        ProjectNumber = project.ProjectNumber,
        Name = project.Name,
        Status = project.Status,
        HealthStatus = project.HealthStatus,
        ProjectType = project.ProjectType,
        SectorType = project.SectorType,
        BillingMethod = project.BillingMethod,
        ContactId = project.ContactId,
        CustomerName = customer,
        ProjectManagerUserId = project.ProjectManagerUserId,
        PlannedStartDate = project.PlannedStartDate,
        PlannedEndDate = project.PlannedEndDate,
        CupCode = project.CupCode,
        CigCode = project.CigCode,
        ContractValue = project.ContractValue,
        PlannedHours = roots.Sum(n => n.PlannedHours),
        ActualHours = roots.Sum(n => n.ActualHours),
        PlannedCost = roots.Sum(n => n.PlannedCost),
        ActualCost = roots.Sum(n => n.ActualCost),
        PlannedRevenue = roots.Sum(n => n.PlannedRevenue),
        ProgressPercentage = project.ProgressPercentage,
        Currency = project.Currency,
    };

    private static PortfolioKpisDto Kpis(IReadOnlyList<PrjProject> all, IReadOnlyList<PrjWbsNode> roots, DateOnly today)
    {
        var byHealth = all.GroupBy(p => p.HealthStatus, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return new PortfolioKpisDto
        {
            ProjectCount = all.Count,
            ByStatus = all.GroupBy(p => p.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            ByHealth = byHealth,
            OverdueCount = all.Count(p => p.PlannedEndDate < today && !DoneStatuses.Contains(p.Status, StringComparer.Ordinal)),
            AtRiskCount = byHealth.GetValueOrDefault("yellow") + byHealth.GetValueOrDefault("red"),
            ContractValue = all.Sum(p => p.ContractValue),
            PlannedHours = roots.Sum(n => n.PlannedHours),
            ActualHours = roots.Sum(n => n.ActualHours),
            PlannedCost = roots.Sum(n => n.PlannedCost),
            ActualCost = roots.Sum(n => n.ActualCost),
            PlannedRevenue = roots.Sum(n => n.PlannedRevenue),
            AverageProgress = all.Count == 0 ? 0m : Math.Round(all.Average(p => p.ProgressPercentage), 2, MidpointRounding.AwayFromZero),
        };
    }

    private async Task<PortfolioResult> HandleCoreAsync(GetPortfolioQuery request, CancellationToken cancellationToken)
    {
        var filtered = PortfolioSelection.Apply(projects.Query(), request.Filter);
        var ordered = filtered.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ProjectListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return new PortfolioResult(result.Map(x => new PortfolioItemDto { Id = x.Id }), Kpis: null);
        }

        var all = await executor.ToListAsync(filtered, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. all.Select(p => p.Id)];
        var roots = (await nodes.ListAsync(n => n.ParentNodeId == null && ids.Contains(n.ProjectId), cancellationToken).ConfigureAwait(false))
            .ToLookup(n => n.ProjectId);
        List<Guid> customers = [.. result.Page!.Items.Select(p => p.ContactId).Distinct()];
        var names = (await contacts.ListAsync(c => customers.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        return new PortfolioResult(result.Map(p => Item(p, [.. roots[p.Id]], names.GetValueOrDefault(p.ContactId))), Kpis(all, [.. roots.SelectMany(g => g)], today));
    }
}
