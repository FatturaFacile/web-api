// <copyright file="BundleDeltas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Builds bundle manifests and deltas.</summary>
public static class BundleDeltas
{
    private const long TombstoneRetentionSeconds = 30L * 24 * 3600;
    private const int HistoryLimit = 50;

    /// <summary>Records the current bundle in the manifest.</summary>
    /// <param name="previous">The stored manifest.</param>
    /// <param name="effective">The texts of the company.</param>
    /// <param name="system">The system texts.</param>
    /// <param name="version">The bundle version.</param>
    /// <param name="now">The unix time.</param>
    /// <returns>The manifest; the previous instance when nothing changed.</returns>
    public static BundleManifest Build(BundleManifest? previous, IReadOnlyDictionary<string, string> effective, IReadOnlyDictionary<string, string> system, string version, long now)
    {
        ArgumentNullException.ThrowIfNull(effective);
        ArgumentNullException.ThrowIfNull(system);
        var systemVersion = BundleVersions.Hash(system);
        if (previous is not null && string.Equals(previous.Version, version, StringComparison.Ordinal) && string.Equals(previous.System, systemVersion, StringComparison.Ordinal))
        {
            return previous;
        }

        var revision = (previous?.Revision ?? 0) + 1;
        var keys = new Dictionary<string, BundleManifestKey>(StringComparer.Ordinal);
        foreach (var (key, value) in effective)
        {
            if (system.TryGetValue(key, out var original) && string.Equals(original, value, StringComparison.Ordinal))
            {
                continue;
            }

            var hash = BundleVersions.Hash(new Dictionary<string, string>(StringComparer.Ordinal) { [key] = value });
            keys[key] = previous?.Keys.FirstOrDefault(k => string.Equals(k.Key, key, StringComparison.Ordinal)).Value switch
            {
                null => new BundleManifestKey(hash, revision, revision),
                { } before when string.Equals(before.Hash, hash, StringComparison.Ordinal) => before,
                { } before => new BundleManifestKey(hash, before.Created, revision),
            };
        }

        var tombstones = Copy(previous?.Tombstones);
        foreach (var key in previous?.Keys.Keys.Where(k => !keys.ContainsKey(k)) ?? [])
        {
            tombstones[key] = new BundleManifestMark(revision, now, systemVersion);
        }

        var history = Copy(previous?.History);
        history[version] = new BundleManifestMark(revision, now, systemVersion);
        return new BundleManifest
        {
            Version = version,
            Revision = revision,
            System = systemVersion,
            SystemChangedAt = previous is not null && string.Equals(previous.System, systemVersion, StringComparison.Ordinal) ? previous.SystemChangedAt : now,
            Keys = keys,
            Tombstones = tombstones
                .Where(t => !keys.ContainsKey(t.Key) && t.Value.Time >= now - TombstoneRetentionSeconds)
                .ToDictionary(t => t.Key, t => t.Value, StringComparer.Ordinal),
            History = history.OrderByDescending(h => h.Value.Revision).Take(HistoryLimit).ToDictionary(h => h.Key, h => h.Value, StringComparer.Ordinal),
        };
    }

    /// <summary>Computes the changes since a version or a moment.</summary>
    /// <param name="manifest">The current manifest.</param>
    /// <param name="effective">The texts of the company.</param>
    /// <param name="sinceVersion">The version of the client.</param>
    /// <param name="sinceTime">The unix time of the last synchronisation.</param>
    /// <returns>The delta, or <see langword="null"/> when the client needs the whole bundle.</returns>
    public static BundleDeltaDto? Delta(BundleManifest manifest, IReadOnlyDictionary<string, string> effective, string? sinceVersion, long? sinceTime)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(effective);
        int since;
        if (!string.IsNullOrEmpty(sinceVersion))
        {
            if (!manifest.History.TryGetValue(sinceVersion, out var known) || !string.Equals(known.System, manifest.System, StringComparison.Ordinal))
            {
                return null;
            }

            since = known.Revision;
        }
        else
        {
            if (sinceTime is not { } time || time < manifest.SystemChangedAt)
            {
                return null;
            }

            var revisions = manifest.History.Values.Where(h => h.Time <= time && string.Equals(h.System, manifest.System, StringComparison.Ordinal)).Select(h => h.Revision).ToList();
            if (revisions.Count == 0)
            {
                return null;
            }

            since = revisions.Max();
        }

        var changed = manifest.Keys.Where(k => k.Value.Touched > since && effective.ContainsKey(k.Key)).ToList();
        return new BundleDeltaDto(
            changed.Where(k => k.Value.Created > since).ToDictionary(k => k.Key, k => effective[k.Key], StringComparer.Ordinal),
            changed.Where(k => k.Value.Created <= since).ToDictionary(k => k.Key, k => effective[k.Key], StringComparer.Ordinal),
            [.. manifest.Tombstones.Where(t => t.Value.Revision > since).Select(t => t.Key).Order(StringComparer.Ordinal)]);
    }

    private static Dictionary<string, BundleManifestMark> Copy(IDictionary<string, BundleManifestMark>? source) =>
        source is null ? [with(StringComparer.Ordinal)] : new Dictionary<string, BundleManifestMark>(source, StringComparer.Ordinal);
}
