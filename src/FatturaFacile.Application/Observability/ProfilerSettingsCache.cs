// <copyright file="ProfilerSettingsCache.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Keeps the stored thresholds for one minute, so that every request does not read them.</summary>
public sealed class ProfilerSettingsCache
{
    private volatile Tuple<ProfilerSettings, DateTime>? _entry;

    /// <summary>Gets the cached thresholds, if still fresh.</summary>
    /// <param name="now">The current instant (UTC).</param>
    /// <returns>The thresholds, or <see langword="null"/>.</returns>
    public ProfilerSettings? Get(DateTime now) => _entry is { } entry && now < entry.Item2 ? entry.Item1 : null;

    /// <summary>Stores the thresholds.</summary>
    /// <param name="settings">The thresholds.</param>
    /// <param name="now">The current instant (UTC).</param>
    public void Set(ProfilerSettings settings, DateTime now) => _entry = Tuple.Create(settings, now.AddMinutes(1));

    /// <summary>Forgets the thresholds.</summary>
    public void Clear() => _entry = null;
}
