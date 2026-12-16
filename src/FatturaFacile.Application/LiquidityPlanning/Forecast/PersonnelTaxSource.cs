// <copyright file="PersonnelTaxSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The estimated components (Laravel "PersonnelTaxSource"): the fixed personnel cost paid every month (the monthly amount of the
/// settings; the payroll runs are not read because the payroll module is not migrated yet) and the periodic taxes: VAT settlements,
/// Swiss VAT returns, F24 delegations of the treasury and the monthly estimate of the settings. The F24 payments of the Italian VAT
/// module are not read: that module has no payment register yet.
/// </summary>
/// <param name="settlements">The VAT settlements.</param>
/// <param name="swissReturns">The Swiss VAT returns.</param>
/// <param name="delegations">The F24 delegations.</param>
public sealed class PersonnelTaxSource(
    IRepository<VatSettlement> settlements,
    IRepository<SwissVatReturn> swissReturns,
    IRepository<F24Delegation> delegations) : IForecastFlowSource
{
    private const int VatPayDay = 16;
    private const int SwissVatDays = 60;
    private const int LastSafeDay = 28;

    private static readonly string[] OpenDelegationStatuses = [F24DelegationStatuses.Draft, F24DelegationStatuses.Validated, F24DelegationStatuses.Generated];

    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private static List<ForecastFlow> Monthly(FlowContext context, decimal? amount, int day, string category, string label)
    {
        if (amount is not { } value || value <= 0m)
        {
            return [];
        }

        List<ForecastFlow> flows = [];
        for (var month = new DateOnly(context.Start.Year, context.Start.Month, 1); month <= context.End; month = month.AddMonths(1))
        {
            var date = month.AddDays(day - 1);
            if (date >= context.Start && date <= context.End)
            {
                flows.Add(new ForecastFlow(date, ForecastFlow.Outflow, ForecastFlow.Estimated, category, label, LiquidityFormat.Round2(value), "lpApi.category." + category));
            }
        }

        return flows;
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        List<ForecastFlow> flows = [];
        flows.AddRange(Monthly(context, context.Settings.PayrollMonthlyOverride, Math.Clamp(context.Settings.PayrollPayDay, 1, LastSafeDay), "payroll", "Payroll"));
        flows.AddRange(await TaxesAsync(context, cancellationToken).ConfigureAwait(false));
        flows.AddRange(Monthly(context, context.Settings.TaxMonthlyEstimate, VatPayDay, "tax", "Tax estimate"));
        return flows;
    }

    private async Task<List<ForecastFlow>> TaxesAsync(FlowContext context, CancellationToken cancellationToken)
    {
        List<ForecastFlow> flows = [];
        foreach (var settlement in await settlements.ListAsync(s => !s.IsPaid && s.PayableAmount > 0m, cancellationToken).ConfigureAwait(false))
        {
            var after = settlement.PeriodTo.AddMonths(1);
            var due = new DateOnly(after.Year, after.Month, VatPayDay);
            if (due <= context.End)
            {
                flows.Add(new ForecastFlow(context.OnOrAfterStart(due), ForecastFlow.Outflow, ForecastFlow.Estimated, "tax", "VAT", LiquidityFormat.Round2(settlement.PayableAmount), "lpApi.category.tax"));
            }
        }

        foreach (var vatReturn in await swissReturns.ListAsync(r => r.SubmittedAt == null && r.Box500PayableAmount > 0m, cancellationToken).ConfigureAwait(false))
        {
            var due = vatReturn.PeriodTo.AddDays(SwissVatDays);
            if (due <= context.End)
            {
                flows.Add(new ForecastFlow(context.OnOrAfterStart(due), ForecastFlow.Outflow, ForecastFlow.Estimated, "tax", "MWST", LiquidityFormat.Round2(vatReturn.Box500PayableAmount), "lpApi.category.tax"));
            }
        }

        var end = context.End;
        var statuses = OpenDelegationStatuses;
        foreach (var delegation in await delegations.ListAsync(d => statuses.Contains(d.Status) && d.PaymentDate <= end && d.TotalPayable > 0m, cancellationToken).ConfigureAwait(false))
        {
            flows.Add(new ForecastFlow(context.OnOrAfterStart(delegation.PaymentDate), ForecastFlow.Outflow, ForecastFlow.Estimated, "tax", "F24", LiquidityFormat.Round2(delegation.TotalPayable), "lpApi.category.tax"));
        }

        return flows;
    }
}
