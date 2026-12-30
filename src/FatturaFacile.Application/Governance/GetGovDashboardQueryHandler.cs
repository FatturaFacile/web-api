// <copyright file="GetGovDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovDashboardQuery"/>.</summary>
/// <param name="risks">The risks.</param>
/// <param name="controls">The controls.</param>
/// <param name="tests">The control tests.</param>
/// <param name="findings">The findings.</param>
/// <param name="actions">The actions.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="plans">The audit plans.</param>
/// <param name="audits">The audits.</param>
/// <param name="clock">The clock.</param>
public sealed class GetGovDashboardQueryHandler(
    IRepository<GovRisk> risks,
    IRepository<GovControl> controls,
    IRepository<GovControlTestRun> tests,
    IRepository<GovFinding> findings,
    IRepository<GovAction> actions,
    IRepository<GovObligation> obligations,
    IRepository<GovAuditPlan> plans,
    IRepository<GovAudit> audits,
    GovernanceClock clock) : IRequestHandler<GetGovDashboardQuery, GovDashboardDto>
{
    private const int PassRateMonths = 12;
    private const int UpcomingDays = 30;

    /// <inheritdoc/>
    public Task<GovDashboardDto> Handle(GetGovDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, int> CountBy(IEnumerable<string> values, IReadOnlyList<string> expected)
    {
        var counts = expected.ToDictionary(v => v, _ => 0, StringComparer.Ordinal);
        foreach (var value in values)
        {
            counts[value] = counts.GetValueOrDefault(value) + 1;
        }

        return counts;
    }

    private static decimal? Percentage(int part, int whole) => whole == 0 ? null : Math.Round(part * 100m / whole, 1, MidpointRounding.AwayFromZero);

    private async Task<GovDashboardDto> HandleCoreAsync(GetGovDashboardQuery request, CancellationToken cancellationToken)
    {
        var basis = string.Equals(request.Basis, "inherent", StringComparison.Ordinal) ? "inherent" : "residual";
        var today = clock.Today;
        return new GovDashboardDto(
            today,
            basis,
            await RisksAsync(basis, today, cancellationToken).ConfigureAwait(false),
            await ControlsAsync(today, cancellationToken).ConfigureAwait(false),
            await FindingsAsync(cancellationToken).ConfigureAwait(false),
            await ActionsAsync(today, cancellationToken).ConfigureAwait(false),
            await ObligationsAsync(today, cancellationToken).ConfigureAwait(false),
            await AuditsAsync(today, cancellationToken).ConfigureAwait(false));
    }

    private async Task<GovDashboardRisksDto> RisksAsync(string basis, DateOnly today, CancellationToken cancellationToken)
    {
        var all = await risks.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        List<GovRisk> live = [.. all.Where(r => GovRiskStatuses.Live.Contains(r.Status, StringComparer.Ordinal))];
        var positions = live.ConvertAll(r => string.Equals(basis, "residual", StringComparison.Ordinal) && r is { ResidualLikelihood: { } likelihood, ResidualImpact: { } impact }
            ? (Likelihood: likelihood, Impact: impact)
            : (r.Likelihood, r.Impact));
        List<GovHeatmapCellDto> cells = [];
        for (var likelihood = 5; likelihood >= 1; likelihood--)
        {
            for (var impact = 1; impact <= 5; impact++)
            {
                var score = likelihood * impact;
                cells.Add(new GovHeatmapCellDto(likelihood, impact, score, GovRiskRating.Of(score), positions.Count(p => p.Likelihood == likelihood && p.Impact == impact)));
            }
        }

        string[] ratings = [GovRiskRating.Low, GovRiskRating.Medium, GovRiskRating.High, GovRiskRating.Critical];
        return new GovDashboardRisksDto(
            live.Count,
            CountBy(all.Select(r => r.Status), [.. GovRiskStatuses.Transitions.Keys]),
            CountBy(positions.Select(p => GovRiskRating.Of(p.Likelihood * p.Impact)), ratings),
            live.Count(r => r.NextReviewDate < today),
            cells);
    }

    private async Task<GovDashboardControlsDto> ControlsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var since = today.AddMonths(-PassRateMonths);
        var results = CountBy((await tests.ListAsync(t => t.TestedOn >= since, cancellationToken).ConfigureAwait(false)).Select(t => t.Result), GovTestResults.All);
        var total = results.Values.Sum();
        var active = await controls.ListAsync(c => c.Status == GovControlStatuses.Active, cancellationToken).ConfigureAwait(false);
        return new GovDashboardControlsDto(
            active.Count,
            active.Count(c => c.NextTestDueDate < today),
            active.Count(c => c.LastTestedAt is null),
            total,
            results,
            Percentage(results[GovTestResults.Pass], total),
            PassRateMonths);
    }

    private async Task<GovDashboardFindingsDto> FindingsAsync(CancellationToken cancellationToken)
    {
        var all = await findings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        List<GovFinding> open = [.. all.Where(f => GovFindingStatuses.StillOpen.Contains(f.Status, StringComparer.Ordinal))];
        return new GovDashboardFindingsDto(
            open.Count,
            CountBy(open.Select(f => f.Severity), GovSeverities.All),
            all.Count(f => string.Equals(f.Status, GovFindingStatuses.RiskAccepted, StringComparison.Ordinal)));
    }

    private async Task<GovDashboardActionsDto> ActionsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var until = today.AddDays(UpcomingDays);
        var pending = GovActionStatuses.StillOpen;
        var open = await actions.ListAsync(a => pending.Contains(a.Status), cancellationToken).ConfigureAwait(false);
        var completed = await actions.CountAsync(a => a.Status == GovActionStatuses.Completed, cancellationToken).ConfigureAwait(false);
        return new GovDashboardActionsDto(open.Count, open.Count(a => a.DueDate < today), open.Count(a => a.DueDate >= today && a.DueDate <= until), completed);
    }

    private async Task<GovDashboardObligationsDto> ObligationsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var until = today.AddDays(UpcomingDays);
        var pending = GovObligationStatuses.Open;
        var open = await obligations.ListAsync(o => pending.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        return new GovDashboardObligationsDto(open.Count, open.Count(o => o.DueDate < today), open.Count(o => o.DueDate >= today && o.DueDate <= until));
    }

    private async Task<GovDashboardAuditsDto> AuditsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var year = today.Year;
        var found = await plans.ListAsync(p => p.Year == year, cancellationToken).ConfigureAwait(false);
        var plan = found.Count > 0 ? found[0] : null;
        var all = await audits.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        List<GovAudit> planned = plan is null ? [] : [.. all.Where(a => a.AuditPlanId == plan.Id && !string.Equals(a.Status, GovAuditStatuses.Cancelled, StringComparison.Ordinal))];
        var closed = planned.Count(a => string.Equals(a.Status, GovAuditStatuses.Closed, StringComparison.Ordinal));
        return new GovDashboardAuditsDto(
            year,
            plan?.Status,
            planned.Count,
            closed,
            Percentage(closed, planned.Count),
            all.Count(a => GovAuditStatuses.Fieldwork.Contains(a.Status, StringComparer.Ordinal)),
            all.Count(a => string.Equals(a.Status, GovAuditStatuses.Planned, StringComparison.Ordinal) && a.PlannedStart < today));
    }
}
