// <copyright file="GeoZoneMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>
/// Matches the destination of a sale and the emitting branch against the zones of a price list. A list without zones applies
/// everywhere; the specificity ranks lists of the same priority: branch, then canton or province, region, country, everywhere.
/// </summary>
public static class GeoZoneMatcher
{
    /// <summary>Trims the codes, upper-cases them (not the branch identifiers) and drops blanks and duplicates.</summary>
    /// <param name="zones">The zones.</param>
    /// <returns>The clean zones.</returns>
    public static GeoZones Normalize(GeoZones? zones) =>
        zones is null
            ? GeoZones.Everywhere
            : new GeoZones(
                Clean(zones.Countries, upper: true),
                Clean(zones.Cantons, upper: true),
                Clean(zones.Regions, upper: true),
                Clean(zones.Provinces, upper: true),
                [.. Clean(zones.BranchIds, upper: false).Select(static id => Guid.TryParse(id, out var parsed) ? parsed.ToString("D") : id)]);

    /// <summary>Scores how specifically a list applies to a destination.</summary>
    /// <param name="zones">The zones of the list.</param>
    /// <param name="country">The destination country.</param>
    /// <param name="canton">The destination canton.</param>
    /// <param name="region">The destination region.</param>
    /// <param name="province">The destination province.</param>
    /// <param name="branchId">The emitting branch.</param>
    /// <returns>The specificity, or <see langword="null"/> when the list does not apply.</returns>
    public static int? Specificity(GeoZones? zones, string? country, string? canton, string? region, string? province, Guid? branchId)
    {
        var clean = Normalize(zones);
        if (clean.Countries.Count + clean.Cantons.Count + clean.Regions.Count + clean.Provinces.Count + clean.BranchIds.Count == 0)
        {
            return 0;
        }

        // The closest match first.
        (IReadOnlyList<string> Zone, string? Value, int Score)[] ranked =
        [
            (clean.BranchIds, branchId?.ToString("D"), 4),
            (clean.Cantons, canton, 3),
            (clean.Provinces, province, 3),
            (clean.Regions, region, 2),
            (clean.Countries, country, 1),
        ];
        return ranked.Where(static r => Matches(r.Zone, r.Value)).Select(static r => (int?)r.Score).FirstOrDefault();
    }

    private static bool Matches(IReadOnlyList<string> zone, string? value) =>
        !string.IsNullOrWhiteSpace(value) && zone.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);

    private static IReadOnlyList<string> Clean(IReadOnlyList<string>? values, bool upper) =>
        [.. (values ?? []).Where(static v => !string.IsNullOrWhiteSpace(v)).Select(v => upper ? v.Trim().ToUpperInvariant() : v.Trim()).Distinct(StringComparer.Ordinal)];
}
