// <copyright file="ScannerProfileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Presents scanner profiles with the number of devices that use them.
/// </summary>
/// <param name="devices">The devices.</param>
public sealed class ScannerProfileReader(IRepository<ScannerDevice> devices)
{
    /// <summary>
    /// Presents the profiles.
    /// </summary>
    /// <param name="profiles">The profiles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per profile, in the order given.</returns>
    public Task<IReadOnlyList<ScannerProfileDto>> PresentAsync(IReadOnlyList<ScannerProfile> profiles, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profiles);
        return PresentCoreAsync(profiles, cancellationToken);
    }

    private static ScannerProfileDto ToDto(ScannerProfile p, int devices) =>
        new(
            p.Id,
            p.Code,
            p.Name,
            p.VendorDriver,
            p.Description,
            WmsJsonText.ToObject(p.ConfigJson),
            WmsJsonText.ToList(p.SymbologiesJson),
            WmsJsonText.ToObject(p.FeedbackRulesJson),
            WmsJsonText.ToObject(p.WedgeJson),
            p.ConflictPolicy,
            p.IsDefault,
            p.IsActive,
            devices,
            p.CreatedAt);

    private async Task<IReadOnlyList<ScannerProfileDto>> PresentCoreAsync(IReadOnlyList<ScannerProfile> profiles, CancellationToken cancellationToken)
    {
        var ids = profiles.Select(p => (Guid?)p.Id).ToList();
        var rows = ids.Count == 0
            ? []
            : await devices.ListAsync(d => ids.Contains(d.ProfileId), cancellationToken).ConfigureAwait(false);
        var counts = rows.GroupBy(d => d.ProfileId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return [.. profiles.Select(p => ToDto(p, counts.GetValueOrDefault(p.Id)))];
    }
}
