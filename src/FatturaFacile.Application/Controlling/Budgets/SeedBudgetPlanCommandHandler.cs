// <copyright file="SeedBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="SeedBudgetPlanCommand"/>: one line for each combination of nature and dimensions of the previous year.</summary>
/// <param name="store">The plans.</param>
/// <param name="actuals">The ledger actuals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedBudgetPlanCommandHandler(BudgetPlanStore store, LedgerActuals actuals, IUnitOfWork unitOfWork)
    : IRequestHandler<SeedBudgetPlanCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(SeedBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(SeedBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var year = request.FiscalYear.Value!.Value;
        var plan = new ControllingBudgetPlan { Code = request.Code.Value!, Name = request.Name.Value!, FiscalYear = year };
        await store.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var entries = await actuals.ReadAsync(year - 1, includeAllocations: false, cancellationToken).ConfigureAwait(false);
        var factor = BudgetMath.Factor(request.UpliftPercent.Value ?? 0m);
        var groups = entries
            .GroupBy(e => (e.NatureType, e.CostCenterId, e.JobId, e.ProductFamilyId, e.CustomerId, e.SalesAgentId))
            .OrderBy(g => g.Key.NatureType, StringComparer.Ordinal);
        foreach (var group in groups)
        {
            var monthly = BudgetMath.Monthly(group);
            var line = new ControllingBudgetLine
            {
                PlanId = plan.Id,
                NatureType = group.Key.NatureType,
                CostCenterId = group.Key.CostCenterId,
                JobId = group.Key.JobId,
                ProductFamilyId = group.Key.ProductFamilyId,
                CustomerId = group.Key.CustomerId,
                SalesAgentId = group.Key.SalesAgentId,
                TargetQuantity = ControllingMath.Amount(group.Sum(e => e.Quantity) * factor),
                DistributionDriver = BudgetContract.SeasonalityDriver,
            };
            line.SetMonths(BudgetMath.Distribute(monthly.Sum() * factor, [.. monthly.Select(Math.Abs)]));
            await store.AddLineAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.CountedAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
