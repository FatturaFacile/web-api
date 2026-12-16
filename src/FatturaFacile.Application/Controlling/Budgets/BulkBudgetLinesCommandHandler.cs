// <copyright file="BulkBudgetLinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="BulkBudgetLinesCommand"/>; the closed months of a rolling forecast cannot change.</summary>
/// <param name="store">The plans.</param>
/// <param name="actuals">The ledger actuals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BulkBudgetLinesCommandHandler(BudgetPlanStore store, LedgerActuals actuals, IUnitOfWork unitOfWork)
    : IRequestHandler<BulkBudgetLinesCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(BulkBudgetLinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyFields(ControllingBudgetLine line, BudgetLineInput input)
    {
        line.NatureType = input.NatureType.Value ?? line.NatureType;
        line.AccountCode = input.AccountCode.Or(line.AccountCode);
        line.CostCenterId = input.CostCenterId.Or(line.CostCenterId);
        line.JobId = input.JobId.Or(line.JobId);
        line.ProductFamilyId = input.ProductFamilyId.Or(line.ProductFamilyId);
        line.CustomerId = input.CustomerId.Or(line.CustomerId);
        line.SalesAgentId = input.SalesAgentId.Or(line.SalesAgentId);
        line.ProductionDepartmentId = input.ProductionDepartmentId.Or(line.ProductionDepartmentId);
        line.CountryCode = input.CountryCode.Or(line.CountryCode)?.ToUpperInvariant();
        line.RegionCode = input.RegionCode.Or(line.RegionCode);
        line.TargetQuantity = input.TargetQuantity.Value ?? line.TargetQuantity;
        line.TargetMarginPercent = input.TargetMarginPercent.Or(line.TargetMarginPercent);
        line.DistributionDriver = input.DistributionDriver.Value ?? line.DistributionDriver;
    }

    private static bool Covers(ControllingBudgetLine line, ControllingLedgerEntry entry) =>
        (line.CostCenterId is null || entry.CostCenterId == line.CostCenterId)
        && (line.JobId is null || entry.JobId == line.JobId);

    private static IReadOnlyList<decimal> Seasonality(ControllingBudgetLine line, IReadOnlyList<ControllingLedgerEntry> prior)
    {
        var matching = prior.Where(e => string.Equals(e.NatureType, line.NatureType, StringComparison.Ordinal) && Covers(line, e));
        return [.. BudgetMath.Monthly(matching).Select(Math.Abs)];
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(BulkBudgetLinesCommand request, CancellationToken cancellationToken)
    {
        var plan = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(plan.Status, BudgetContract.Draft, StringComparison.Ordinal))
        {
            throw ControllingErrors.BudgetPlanNotDraft();
        }

        var existing = (await store.LinesAsync(plan.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        IReadOnlyList<ControllingLedgerEntry>? prior = null;
        for (var index = 0; index < request.Lines.Count; index++)
        {
            var input = request.Lines[index];
            ControllingBudgetLine? line = null;
            if (input.Id.Value is { } id && !existing.TryGetValue(id, out line))
            {
                throw ControllingErrors.BudgetLineNotFound();
            }

            var isNew = line is null;
            line ??= new ControllingBudgetLine { PlanId = plan.Id };
            var before = line.GetMonths();
            ApplyFields(line, input);
            IReadOnlyList<decimal> months;
            if (input.Months.Count > 0)
            {
                months = [.. before.Select((value, month) => input.Months.TryGetValue(month + 1, out var sent) ? ControllingMath.Amount(sent) : value)];
            }
            else if (input.AnnualTotal.Value is { } total)
            {
                var weights = input.DistributionDriver.Value switch
                {
                    BudgetContract.SeasonalityDriver => Seasonality(
                        line,
                        prior ??= await actuals.ReadAsync(plan.FiscalYear - 1, includeAllocations: false, cancellationToken).ConfigureAwait(false)),
                    BudgetContract.WeightsDriver => input.Weights.Value ?? [],
                    _ => [],
                };
                months = BudgetMath.Distribute(total, weights);
                line.DistributionDriver = input.DistributionDriver.Value ?? BudgetContract.EqualDriver;
            }
            else
            {
                throw ControllingErrors.BudgetLineNeedsAmounts(index.ToString(CultureInfo.InvariantCulture));
            }

            if (!isNew
                && string.Equals(plan.PlanType, BudgetContract.RollingForecast, StringComparison.Ordinal)
                && plan.CutoffMonth is { } cutoff
                && !months.Take(cutoff).SequenceEqual(before.Take(cutoff)))
            {
                throw ControllingErrors.BudgetClosedMonth();
            }

            line.SetMonths(months);
            if (isNew)
            {
                await store.AddLineAsync(line, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
    }

}
