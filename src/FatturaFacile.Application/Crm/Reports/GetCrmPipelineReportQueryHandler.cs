// <copyright file="GetCrmPipelineReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Handles <see cref="GetCrmPipelineReportQuery"/>.</summary>
/// <param name="deals">The deals.</param>
/// <param name="stages">The stages.</param>
/// <param name="people">The people.</param>
public sealed class GetCrmPipelineReportQueryHandler(
    IRepository<CrmOpportunity> deals,
    IRepository<CrmPipelineStage> stages,
    IWorkflowPeopleDirectory people)
    : IRequestHandler<GetCrmPipelineReportQuery, CrmPipelineReportDto>
{
    /// <inheritdoc/>
    public Task<CrmPipelineReportDto> Handle(GetCrmPipelineReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Sum(IEnumerable<CrmOpportunity> rows) => CrmText.Money(rows.Sum(d => d.Amount));

    private static string Weighted(IEnumerable<CrmOpportunity> rows) => CrmText.Money(rows.Sum(d => d.Amount * d.Probability / 100m));

    private async Task<CrmPipelineReportDto> HandleCoreAsync(GetCrmPipelineReportQuery request, CancellationToken cancellationToken)
    {
        var (from, to, owner) = (request.From, request.To, request.OwnerUserId);
        var (first, last) = (from ?? DateOnly.MinValue, to ?? DateOnly.MaxValue);
        var found = await deals.ListAsync(
            d => d.Status == CrmOpportunityStatuses.Open && (owner == null || d.OwnerUserId == owner),
            cancellationToken).ConfigureAwait(false);
        var open = found.Where(d => d.ExpectedCloseDate >= first && d.ExpectedCloseDate <= last).ToList();
        var ordered = (await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Sequence).ToList();
        var byStage = ordered
            .Select(s => (Stage: s, Rows: open.Where(d => d.StageId == s.Id).ToList()))
            .Where(g => g.Rows.Count > 0 || g.Stage is { IsActive: true, IsWon: false, IsLost: false })
            .Select(g => new CrmPipelineStageRowDto(
                g.Stage.Id,
                g.Stage.Code,
                CrmText.Label(g.Stage.Translations, g.Stage.Name),
                g.Stage.DefaultProbability,
                g.Rows.Count,
                Sum(g.Rows),
                Weighted(g.Rows)))
            .ToList();
        var ownerIds = open.Where(d => d.OwnerUserId is not null).Select(d => d.OwnerUserId!.Value).Distinct().ToList();
        var names = await people.NamesAsync(ownerIds, cancellationToken).ConfigureAwait(false);
        var byOwner = open
            .GroupBy(d => d.OwnerUserId)
            .Select(g => new CrmPipelineOwnerRowDto(g.Key, g.Key is { } id && names.TryGetValue(id, out var name) ? name : null, g.Count(), Sum(g), Weighted(g)))
            .OrderBy(r => r.OwnerName, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return new CrmPipelineReportDto(byStage, byOwner, new CrmPipelineTotalsDto(open.Count, Sum(open), Weighted(open)));
    }
}
