// <copyright file="GetCmmsAssetSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Handles <see cref="GetCmmsAssetSummaryQuery"/>.</summary>
/// <param name="reader">The report reader.</param>
/// <param name="orders">The work orders.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsAssetSummaryQueryHandler(CmmsReportReader reader, IRepository<MaintenanceWorkOrder> orders, IDateTimeProvider clock)
    : IRequestHandler<GetCmmsAssetSummaryQuery, CmmsAssetSummaryDto>
{
    /// <inheritdoc/>
    public Task<CmmsAssetSummaryDto> Handle(GetCmmsAssetSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsAssetSummaryDto> HandleCoreAsync(GetCmmsAssetSummaryQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = CmmsReportRules.Period(request.Scope, clock.UtcNow);
        var all = await reader.AssetsAsync(cancellationToken).ConfigureAwait(false);
        var asset = all.FirstOrDefault(x => x.Id == request.Id) ?? throw CmmsErrors.AssetNotFound();
        var subtree = all.Where(x => x.Chain.Contains(asset.Id)).Select(x => x.Id).ToList();
        var work = await orders.ListAsync(x => subtree.Contains(x.AssetId) && x.Status != MaintenanceStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        var failures = await reader.FailuresAsync(from, to, cancellationToken).ConfigureAwait(false);
        var metrics = CmmsReliability.Calculate(failures.Where(x => subtree.Contains(x.AssetId)).Select(x => x.Times), from, to, asset.HoursPerDay, clock.UtcNow);
        var byId = all.ToDictionary(x => x.Id);
        return new CmmsAssetSummaryDto
        {
            OpenWorkOrders = work.Count(x => MaintenanceStatuses.Open.Contains(x.Status, StringComparer.Ordinal)),
            TotalMaintenanceCost = work.Sum(x => x.TotalCost),
            AvailabilityPercentage = metrics.AvailabilityPercentage,
            MtbfHours = metrics.MtbfHours,
            MttrHours = metrics.MttrHours,
            FailuresCount = metrics.FailuresCount,
            DowntimeMinutes = metrics.DowntimeMinutes,
            ChildrenCount = all.Count(x => x.ParentId == asset.Id),
            Breadcrumb = [.. asset.Chain.Where(byId.ContainsKey).Select(x => new CmmsBreadcrumbDto(x, byId[x].Code, byId[x].Name, byId[x].Level))],
        };
    }
}
