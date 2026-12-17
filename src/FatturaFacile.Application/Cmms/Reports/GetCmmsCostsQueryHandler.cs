// <copyright file="GetCmmsCostsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Handles <see cref="GetCmmsCostsQuery"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsCostsQueryHandler(IRepository<MaintenanceWorkOrder> orders, IRepository<ManagedAsset> assets, IDateTimeProvider clock)
    : IRequestHandler<GetCmmsCostsQuery, CmmsCostReportDto>
{
    /// <inheritdoc/>
    public Task<CmmsCostReportDto> Handle(GetCmmsCostsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Scope, cancellationToken);
    }

    private async Task<CmmsCostReportDto> HandleCoreAsync(CmmsReportScope scope, CancellationToken cancellationToken)
    {
        var (from, to) = CmmsReportRules.Period(scope, clock.UtcNow);
        var rows = await orders.ListAsync(x => x.Status != MaintenanceStatuses.Cancelled && x.CreatedAt >= from && x.CreatedAt <= to, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(x => x.AssetId).Distinct().ToList();
        var named = (await assets.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var byAsset = rows
            .GroupBy(x => x.AssetId)
            .Select(x => new CmmsAssetCostDto(
                x.Key,
                named.GetValueOrDefault(x.Key)?.AssetNumber,
                named.GetValueOrDefault(x.Key)?.Name,
                x.Sum(y => y.LaborCost),
                x.Sum(y => y.PartsCost),
                x.Sum(y => y.TotalCost)))
            .OrderByDescending(x => x.Total)
            .ToList();
        var byMonth = rows
            .GroupBy(x => x.CreatedAt!.Value.ToString("yyyy-MM", CultureInfo.InvariantCulture), StringComparer.Ordinal)
            .OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => new CmmsMonthCostDto(x.Key, x.Sum(y => y.LaborCost), x.Sum(y => y.PartsCost), x.Sum(y => y.TotalCost)))
            .ToList();
        return new CmmsCostReportDto(byAsset, byMonth);
    }
}
