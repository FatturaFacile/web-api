// <copyright file="GenerateRollingForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="GenerateRollingForecastCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="actuals">The ledger actuals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateRollingForecastCommandHandler(BudgetPlanStore store, LedgerActuals actuals, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateRollingForecastCommand, BudgetPlanDto>
{
    /// <inheritdoc/>
    public Task<BudgetPlanDto> Handle(GenerateRollingForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Clip(string text, int length) => text.Length <= length ? text : text[..length];

    private async Task<BudgetPlanDto> HandleCoreAsync(GenerateRollingForecastCommand request, CancellationToken cancellationToken)
    {
        var budget = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var cutoff = request.CutoffMonth.Value!.Value;
        var code = request.Code.Value;
        if (string.IsNullOrEmpty(code))
        {
            var suffix = string.Create(CultureInfo.InvariantCulture, $"-RF{cutoff}");
            code = Clip(budget.Code, BudgetRules.CodeLength - suffix.Length) + suffix;
            if (await store.CodeTakenAsync(code, exceptId: null, cancellationToken).ConfigureAwait(false))
            {
                throw ControllingErrors.BudgetCodeTaken();
            }
        }

        var plan = new ControllingBudgetPlan
        {
            Code = code,
            Name = Clip(string.Create(CultureInfo.InvariantCulture, $"{budget.Name} — rolling forecast M{cutoff}"), BudgetRules.NameLength),
            FiscalYear = budget.FiscalYear,
            PlanType = BudgetContract.RollingForecast,
            ParentPlanId = budget.Id,
            CutoffMonth = cutoff,
            CurrencyCode = budget.CurrencyCode,
        };
        await store.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(budget.Id, cancellationToken).ConfigureAwait(false);
        var entries = await actuals.ReadAsync(budget.FiscalYear, includeAllocations: false, cancellationToken).ConfigureAwait(false);
        var assigned = BudgetMath.Assign(lines, entries);
        var method = request.Method.Value ?? BudgetContract.RunRate;
        foreach (var source in lines)
        {
            var (months, quantity) = BudgetMath.Forecast(source, [.. assigned[source.Id]], cutoff, method, request.Overrides.GetValueOrDefault(source.Id));
            var line = new ControllingBudgetLine
            {
                PlanId = plan.Id,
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
                TargetQuantity = quantity,
                DistributionDriver = BudgetContract.ManualDriver,
            };
            line.SetMonths(months);
            await store.AddLineAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
