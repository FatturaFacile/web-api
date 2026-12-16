// <copyright file="ReforecastBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Handles <see cref="ReforecastBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="copier">The draft factory.</param>
/// <param name="actuals">The actuals.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReforecastBudgetVersionCommandHandler(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    BudgetVersionCopier copier,
    BudgetActuals actuals,
    BudgetVersionPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<ReforecastBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(ReforecastBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(ReforecastBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var source = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        if (!BudgetVersionRules.IsApproved(source))
        {
            throw BudgetErrors.ReforecastBaseNotApproved();
        }

        var sourceId = source.Id;
        var sourceLines = await lines.ListAsync(l => l.VersionId == sourceId, cancellationToken).ConfigureAwait(false);
        if (sourceLines.Count == 0)
        {
            throw BudgetErrors.ReforecastNoLines();
        }

        var from = request.FromPeriod.Value!.Value;
        var forecast = BudgetVersionCopier.DraftOf(source, request.Name.Value!, request.Description.Value, BudgetVersionTypes.RollingForecast);
        forecast.ReforecastFromPeriod = from;
        await copier.AddAsync(forecast, cancellationToken).ConfigureAwait(false);

        var closed = await ClosedAsync(source, from, cancellationToken).ConfigureAwait(false);
        var factor = 1m + ((request.AdjustmentPercent.Value ?? 0m) / 100m);
        int[] open = [.. Enumerable.Range(from, BudgetPeriods.Count - from + 1)];
        foreach (var combo in sourceLines.GroupBy(l => new BudgetLineKey(l.AccountId, l.CostCenterId, l.ProjectId)))
        {
            var baseAmounts = combo.GroupBy(l => l.Period).ToDictionary(g => g.Key, g => g.Sum(l => l.Amount));
            var closedTotal = 0m;
            for (var period = 1; period < from; period++)
            {
                var actual = closed.GetValueOrDefault((combo.Key, period));
                closedTotal += actual;
                await AddLineAsync(forecast.Id, combo.Key, period, new BudgetLineValues(actual, BudgetLineSources.Actual), cancellationToken).ConfigureAwait(false);
            }

            var amounts = BudgetReforecast.Open(baseAmounts, open, request.Mode.Value ?? BudgetReforecastModes.KeepAnnualTarget, closedTotal, factor);
            foreach (var (period, amount) in amounts)
            {
                await AddLineAsync(forecast.Id, combo.Key, period, new BudgetLineValues(amount, BudgetLineSources.Reforecast), cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(forecast, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Dictionary<(BudgetLineKey Key, int Period), decimal>> ClosedAsync(BudgetVersion source, int from, CancellationToken cancellationToken)
    {
        if (from <= 1)
        {
            return [];
        }

        var first = BudgetPeriods.FirstMonth(source);
        var rows = await actuals.MonthlyAsync(first, first.AddMonths(from - 1).AddDays(-1), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(r => (r.Key, BudgetPeriods.MonthsBetween(first, r.Month) + 1), r => r.Amount);
    }

    private Task AddLineAsync(Guid versionId, BudgetLineKey key, int period, BudgetLineValues values, CancellationToken cancellationToken) =>
        lines.AddAsync(
            new BudgetLine
            {
                VersionId = versionId,
                AccountId = key.AccountId,
                CostCenterId = key.CostCenterId,
                ProjectId = key.ProjectId,
                Period = period,
                Amount = values.Amount,
                Source = values.Source,
            },
            cancellationToken);
}
