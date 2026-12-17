// <copyright file="CmmsPlanEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Turns the plans that fall due into preventive work orders, one per cycle and never while one is open.</summary>
/// <param name="assetBook">The asset reader.</param>
/// <param name="book">The plan reader.</param>
/// <param name="raiser">Opens the work orders.</param>
/// <param name="plans">The plans.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="orderDetails">The CMMS work order details.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsPlanEvaluator(
    CmmsAssetBook assetBook,
    CmmsPlanBook book,
    CmmsWorkOrderRaiser raiser,
    IRepository<MaintenancePlan> plans,
    IRepository<ManagedAsset> assets,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<CmmsWorkOrderDetail> orderDetails,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>Gets the current reading of the meter a plan counts on.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The reading, zero when there is none.</returns>
    public Task<decimal> ReadingAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return ReadingCoreAsync(plan, cancellationToken);
    }

    /// <summary>Generates the work orders of the due plans, of one asset or of all.</summary>
    /// <param name="assetId">The asset, or all when absent.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The generated work orders.</returns>
    public async Task<IReadOnlyList<CmmsWorkOrderDto>> EvaluateAsync(Guid? assetId, CancellationToken cancellationToken)
    {
        var active = await plans.ListAsync(x => x.IsActive && x.AssetId != null && (assetId == null || x.AssetId == assetId), cancellationToken).ConfigureAwait(false);
        return await GenerateAsync(active, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Generates the work orders of the due plans that have CMMS data.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The generated work orders.</returns>
    public async Task<IReadOnlyList<CmmsWorkOrderDto>> EvaluateOwnAsync(CancellationToken cancellationToken)
    {
        var own = (await book.PlanIdsAsync(cancellationToken).ConfigureAwait(false)).ToList();
        var active = await plans.ListAsync(x => x.IsActive && x.AssetId != null && own.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        return await GenerateAsync(active, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Tells whether a plan has a work order that is not completed or cancelled.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>Whether one is open.</returns>
    public Task<bool> HasOpenOrderAsync(Guid planId, CancellationToken cancellationToken)
    {
        var open = MaintenanceStatuses.Open;
        return orders.AnyAsync(x => x.PlanId == planId && open.Contains(x.Status), cancellationToken);
    }

    private async Task<IReadOnlyList<CmmsWorkOrderDto>> GenerateAsync(IReadOnlyList<MaintenancePlan> active, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var generated = new List<CmmsWorkOrderDto>();
        foreach (var plan in active.OrderBy(x => x.PlanCode, StringComparer.Ordinal))
        {
            if (!await IsDueAsync(plan, today, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var key = CmmsWorkOrderRaiser.CycleKey(plan);
            if (await HasOpenOrderAsync(plan.Id, cancellationToken).ConfigureAwait(false)
                || await orderDetails.AnyAsync(x => x.CycleKey == key, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            generated.Add(await raiser.CreateAsync(plan, key, cancellationToken).ConfigureAwait(false));
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return generated;
    }

    private async Task<decimal> ReadingCoreAsync(MaintenancePlan plan, CancellationToken cancellationToken)
    {
        if (plan.MeterCode is not { } code)
        {
            return 0m;
        }

        var latest = await assetBook.LatestReadingAsync(plan.AssetId!.Value, code, DateTime.MaxValue, cancellationToken).ConfigureAwait(false);
        return latest?.ReadingValue ?? 0m;
    }

    private async Task<bool> IsDueAsync(MaintenancePlan plan, DateOnly today, CancellationToken cancellationToken)
    {
        var assetId = plan.AssetId!.Value;
        var closed = AssetStatuses.ClosedStatuses;
        if (await assets.AnyAsync(x => x.Id == assetId && closed.Contains(x.Status), cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        var (profile, _) = await assetBook.ProfileAsync(assetId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(profile.OperationalStatus, "decommissioned", StringComparison.Ordinal))
        {
            return false;
        }

        var detail = await book.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
        var reading = await ReadingCoreAsync(plan, cancellationToken).ConfigureAwait(false);
        return CmmsDueState.Of(CmmsPlanVocabulary.ToTrigger(plan.TriggerType), plan.NextDueDate, plan.NextDueMeter, reading, today, plan.LeadTimeDays, detail.ToleranceDays).Due;
    }
}
