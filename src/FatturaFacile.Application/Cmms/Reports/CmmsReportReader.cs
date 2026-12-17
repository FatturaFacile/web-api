// <copyright file="CmmsReportReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the assets, work orders and failures the reports are computed from.</summary>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="assetDetails">The CMMS asset details.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The statuses and causes.</param>
/// <param name="assetBook">The asset reader.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsReportReader(
    IRepository<ManagedAsset> assets,
    IRepository<QmcPlantAssetProfile> profiles,
    IRepository<CmmsAssetDetail> assetDetails,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    CmmsAssetBook assetBook)
{
    /// <summary>Gets the assets below one, itself included.</summary>
    /// <param name="all">The assets.</param>
    /// <param name="assetId">The root; every asset when absent.</param>
    /// <returns>The identifiers, or <see langword="null"/> for every asset.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The asset is not in the registry.</exception>
    public static IReadOnlySet<Guid>? Scope(IReadOnlyList<CmmsReportAsset> all, string? assetId)
    {
        ArgumentNullException.ThrowIfNull(all);
        return Guid.TryParse(assetId, out var root) ? Subtree(all, root) : null;
    }

    /// <summary>Gets the assets of the registry, ordered by code.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The assets.</returns>
    public async Task<IReadOnlyList<CmmsReportAsset>> AssetsAsync(CancellationToken cancellationToken)
    {
        var closed = AssetStatuses.ClosedStatuses;
        var rows = await assets.ListAsync(x => !closed.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var profileByAsset = (await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var detailByAsset = (await assetDetails.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var hierarchy = await assetBook.HierarchyAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(x => x.AssetNumber, StringComparer.Ordinal).Select(x =>
            {
                var profile = profileByAsset.GetValueOrDefault(x.Id);
                return new CmmsReportAsset(
                    x.Id,
                    x.ParentAssetId,
                    x.AssetNumber,
                    x.Name,
                    CmmsVocabulary.ToLevel(profile?.NodeType),
                    CmmsVocabulary.ToStatus(profile?.OperationalStatus),
                    detailByAsset.GetValueOrDefault(x.Id)?.OperatingHoursPerDay ?? CmmsVocabulary.DefaultOperatingHoursPerDay,
                    hierarchy.Chain(x.Id));
            }),
        ];
    }

    /// <summary>Gets the corrective failures that overlap a period.</summary>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The failures; drafts and cancelled orders are left out.</returns>
    public async Task<IReadOnlyList<CmmsReportFailure>> FailuresAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var rows = await orders.ListAsync(
            x => x.Status != MaintenanceStatuses.Cancelled && x.DowntimeStartedAt <= to && (x.DowntimeEndedAt ?? to) >= from,
            cancellationToken).ConfigureAwait(false);
        rows = [.. rows.Where(x => string.Equals(CmmsWorkOrderVocabulary.Type(x.MaintenanceType), CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal))];
        var ids = rows.Select(x => x.Id).ToList();
        var quality = (await qualityDetails.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId);
        return
        [
            .. rows
                .Where(x => !string.Equals(CmmsWorkOrderVocabulary.Status(x.Status, quality.GetValueOrDefault(x.Id)?.ExtendedStatus), CmmsWorkOrderVocabulary.Draft, StringComparison.Ordinal))
                .Select(x =>
                {
                    var data = quality.GetValueOrDefault(x.Id);
                    var cause = string.IsNullOrWhiteSpace(data?.Cause) ? data?.FailureCode : data.Cause;
                    var minutes = x.DowntimeEndedAt is { } restored ? (decimal)(restored - x.DowntimeStartedAt!.Value).TotalMinutes : x.DowntimeHours * 60m;
                    return new CmmsReportFailure(
                        x.AssetId,
                        new CmmsFailure(x.DowntimeStartedAt!.Value, x.DowntimeEndedAt, x.StartedAt, x.CompletedAt),
                        (int)Math.Round(minutes, MidpointRounding.AwayFromZero),
                        cause ?? string.Empty);
                }),
        ];
    }

    private static HashSet<Guid> Subtree(IReadOnlyList<CmmsReportAsset> all, Guid root) => all.Any(x => x.Id == root)
        ? [.. all.Where(x => x.Chain.Contains(root)).Select(x => x.Id)]
        : throw CmmsErrors.ReportAssetInvalid();
}
