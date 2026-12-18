// <copyright file="GetControlTowerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>
/// Handles <see cref="GetControlTowerQuery"/>: for each baseline cost line of the latest version, the exposure (committed,
/// received and actual), the estimate to complete (the manual one, else the revised budget not yet exposed) and the estimate
/// at completion (exposure plus estimate to complete), with the totals and the margins.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="budgets">The baseline budgets.</param>
/// <param name="lines">The baseline cost lines.</param>
/// <param name="commitments">The cost commitments.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="derogations">The derogations.</param>
public sealed class GetControlTowerQueryHandler(
    ProjectBook projects,
    IRepository<PrjBaselineBudget> budgets,
    IRepository<PrjBaselineWbsCostLine> lines,
    IRepository<PrjCostCommitment> commitments,
    IRepository<PrjWipValuation> valuations,
    IRepository<PrjPoBudgetDerogation> derogations) : IRequestHandler<GetControlTowerQuery, ControlTowerDto>
{
    /// <inheritdoc/>
    public Task<ControlTowerDto> Handle(GetControlTowerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ControlTowerRowDto Row(PrjBaselineWbsCostLine line, PrjCostCommitment? commitment)
    {
        var committed = commitment?.CommittedUninvoicedAmount ?? 0m;
        var accrued = commitment?.ReceivedUninvoicedAccrualAmount ?? 0m;
        var actual = commitment?.ActualInvoicedOrLaborAmount ?? 0m;
        var exposure = committed + accrued + actual;
        var etc = line.ManualEtcOverride ?? Math.Max(line.RevisedBudget - exposure, 0m);
        return new ControlTowerRowDto
        {
            Id = line.Id,
            WbsNodeId = line.WbsNodeId,
            CostCategory = line.CostCategory,
            BaselineCost = line.TotalBaselineCost,
            ApprovedVariations = line.ApprovedVariations,
            RevisedBudget = line.RevisedBudget,
            CommittedUninvoiced = committed,
            ReceivedAccrued = accrued,
            ActualInvoicedLabor = actual,
            TotalExposure = exposure,
            Etc = etc,
            Eac = actual + accrued + committed + etc,
            ManualEtcOverride = line.ManualEtcOverride,
        };
    }

    private async Task<ControlTowerDto> HandleCoreAsync(GetControlTowerQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var budget = (await budgets.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(b => b.VersionNumber).FirstOrDefault();
        var found = await LinesOfAsync(budget, cancellationToken).ConfigureAwait(false);
        var exposure = (await commitments.ListAsync(c => c.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => (c.WbsNodeId, c.CostCategory));
        var rows = found.Select(line => Row(line, exposure.GetValueOrDefault((line.WbsNodeId, line.CostCategory)))).ToList();
        var revenue = budget?.ContractedRevenueAmount ?? 0m;
        var baseline = rows.Sum(r => r.BaselineCost);
        var totalExposure = rows.Sum(r => r.TotalExposure);
        var totalEtc = rows.Sum(r => r.Etc);
        var totalEac = totalExposure + totalEtc;
        var latest = (await valuations.ListAsync(v => v.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(v => v.AsOfDate).FirstOrDefault();
        var pending = await derogations.ListAsync(d => d.ProjectId == project.Id && d.Status == PrjLedgerVocabulary.DerogationPending, cancellationToken).ConfigureAwait(false);
        return new ControlTowerDto
        {
            ProjectId = project.Id,
            Budget = budget is null ? null : BaselineBudgetDto.From(budget),
            Kpis = new ControlTowerKpisDto
            {
                ContractedRevenue = revenue,
                TotalBaseline = baseline,
                TotalVariations = rows.Sum(r => r.ApprovedVariations),
                TotalRevisedBudget = rows.Sum(r => r.RevisedBudget),
                TotalCommitted = rows.Sum(r => r.CommittedUninvoiced),
                TotalAccrued = rows.Sum(r => r.ReceivedAccrued),
                TotalActual = rows.Sum(r => r.ActualInvoicedLabor),
                TotalExposure = totalExposure,
                TotalEtc = totalEtc,
                TotalEac = totalEac,
                InitialMarginPct = revenue > 0m ? Math.Round((revenue - baseline) / revenue * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
                ExpectedMarginPct = revenue > 0m ? Math.Round((revenue - totalEac) / revenue * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
                CfoRedAlert = revenue > 0m && totalEac > revenue,
            },
            WbsRows = rows,
            LatestValuation = latest is null ? null : WipValuationDto.From(latest),
            PendingDerogations = [.. pending.Select(DerogationDto.From)],
        };
    }

    private async Task<IReadOnlyList<PrjBaselineWbsCostLine>> LinesOfAsync(PrjBaselineBudget? budget, CancellationToken cancellationToken) =>
        budget is null ? [] : await lines.ListAsync(l => l.BaselineBudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
}
