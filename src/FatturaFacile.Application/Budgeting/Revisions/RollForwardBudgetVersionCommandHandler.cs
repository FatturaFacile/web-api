// <copyright file="RollForwardBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Handles <see cref="RollForwardBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="copier">The draft factory.</param>
/// <param name="actuals">The actuals.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RollForwardBudgetVersionCommandHandler(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    BudgetVersionCopier copier,
    BudgetActuals actuals,
    BudgetAuditTrail audit,
    IDateTimeProvider clock,
    BudgetVersionPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<RollForwardBudgetVersionCommand, BudgetVersionDto>
{
    private const int NameMaxLength = 160;

    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(RollForwardBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BudgetVersion Window(BudgetVersion source, DateOnly start, string name, int closed) => new()
    {
        Name = name,
        Description = source.Description,
        FiscalYear = start.Year,
        YearStart = start,
        VersionType = BudgetVersionTypes.RollingForecast,
        Currency = source.Currency,
        Granularity = BudgetGranularities.Monthly,
        BaseVersionId = source.Id,
        ReforecastFromPeriod = closed + 1,
        RollingHorizonMonths = BudgetPeriods.Count,
        SeasonalWeightsJson = source.SeasonalWeightsJson,
    };

    private async Task<BudgetVersionDto> HandleCoreAsync(RollForwardBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var source = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        if (!string.Equals(source.VersionType, BudgetVersionTypes.RollingForecast, StringComparison.Ordinal) || !BudgetVersionRules.IsApproved(source))
        {
            throw BudgetErrors.RollForwardBase();
        }

        var shift = request.ShiftMonths.Value ?? 1;
        var start = BudgetPeriods.FirstMonth(source).AddMonths(shift);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var closed = Math.Clamp(BudgetPeriods.MonthsBetween(start, today), 0, BudgetPeriods.Count);
        var name = request.Name.Value ?? $"{source.Name} {start.ToString("yyyy-MM", CultureInfo.InvariantCulture)}";
        var rolled = Window(source, start, name[..Math.Min(name.Length, NameMaxLength)], closed);
        await copier.AddAsync(rolled, cancellationToken).ConfigureAwait(false);

        var past = new Dictionary<(BudgetLineKey Key, DateOnly Month), decimal>();
        if (closed > 0)
        {
            var rows = await actuals.MonthlyAsync(start, start.AddMonths(closed).AddDays(-1), cancellationToken).ConfigureAwait(false);
            past = rows.ToDictionary(r => (r.Key, r.Month), r => r.Amount);
        }

        var factor = 1m + ((request.AdjustmentPercent.Value ?? 0m) / 100m);
        var sourceId = source.Id;
        var sourceLines = await lines.ListAsync(l => l.VersionId == sourceId, cancellationToken).ConfigureAwait(false);
        foreach (var combo in sourceLines.GroupBy(l => new BudgetLineKey(l.AccountId, l.CostCenterId, l.ProjectId)))
        {
            var baseAmounts = combo.GroupBy(l => l.Period).ToDictionary(g => g.Key, g => g.Sum(l => l.Amount));
            for (var period = 1; period <= BudgetPeriods.Count; period++)
            {
                var isClosed = period <= closed;

                // The months at the end of the new window repeat the same month of the base window.
                var origin = ((period + shift - 1) % BudgetPeriods.Count) + 1;
                var amount = isClosed
                    ? past.GetValueOrDefault((combo.Key, start.AddMonths(period - 1)))
                    : BudgetNumbers.Round(baseAmounts.GetValueOrDefault(origin) * factor, 2);
                await lines.AddAsync(
                    new BudgetLine
                    {
                        VersionId = rolled.Id,
                        AccountId = combo.Key.AccountId,
                        CostCenterId = combo.Key.CostCenterId,
                        ProjectId = combo.Key.ProjectId,
                        Period = period,
                        Amount = amount,
                        Source = isClosed ? BudgetLineSources.Actual : BudgetLineSources.Reforecast,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        var details = new BudgetAuditDetails
        {
            ToStatus = rolled.Status,
            Payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["base_id"] = source.Id, ["shift_months"] = shift, ["closed_periods"] = closed },
        };
        await audit.RecordAsync(rolled.Id, "roll_forward", details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(rolled, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
