// <copyright file="CloneBudgetPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="CloneBudgetPlanCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloneBudgetPlanCommandHandler(BudgetPlanStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<CloneBudgetPlanCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(CloneBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ControllingBudgetLine Copy(ControllingBudgetLine source, Guid planId, decimal factor)
    {
        var line = new ControllingBudgetLine
        {
            PlanId = planId,
            AccountCode = source.AccountCode,
            NatureType = source.NatureType,
            CostCenterId = source.CostCenterId,
            JobId = source.JobId,
            ProductFamilyId = source.ProductFamilyId,
            CustomerId = source.CustomerId,
            CountryCode = source.CountryCode,
            RegionCode = source.RegionCode,
            SalesAgentId = source.SalesAgentId,
            ProductionDepartmentId = source.ProductionDepartmentId,
            TargetQuantity = source.TargetQuantity,
            TargetMarginPercent = source.TargetMarginPercent,
            DistributionDriver = source.DistributionDriver,
        };
        line.SetMonths([.. source.GetMonths().Select(m => ControllingMath.Amount(m * factor))]);
        return line;
    }

    private async Task<BudgetPlanDto> HandleCoreAsync(CloneBudgetPlanCommand request, CancellationToken cancellationToken)
    {
        var source = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var plan = new ControllingBudgetPlan
        {
            Code = request.Code.Value!,
            Name = request.Name.Value!,
            FiscalYear = source.FiscalYear,
            PlanType = request.PlanType.Value ?? source.PlanType,
            ParentPlanId = source.Id,
            CutoffMonth = source.CutoffMonth,
            CurrencyCode = source.CurrencyCode,
            Notes = source.Notes,
        };
        await store.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var factor = BudgetMath.Factor(request.UpliftPercent.Value ?? 0m);
        foreach (var line in await store.LinesAsync(source.Id, cancellationToken).ConfigureAwait(false))
        {
            await store.AddLineAsync(Copy(line, plan.Id, factor), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.CountedAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
