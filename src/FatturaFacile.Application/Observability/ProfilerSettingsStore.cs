// <copyright file="ProfilerSettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>Reads and writes the profiler thresholds over the configured defaults.</summary>
/// <param name="settings">The stored settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="cache">The cache.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The defaults.</param>
public sealed class ProfilerSettingsStore(
    IRepository<ObservabilitySetting> settings,
    IUnitOfWork unitOfWork,
    ProfilerSettingsCache cache,
    IDateTimeProvider clock,
    IOptions<ObservabilityOptions> options)
{
    private const string Key = "profiler";

    /// <summary>Gets the effective thresholds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The thresholds.</returns>
    public async Task<ProfilerSettings> GetAsync(CancellationToken cancellationToken)
    {
        if (cache.Get(clock.UtcNow) is { } cached)
        {
            return cached;
        }

        var rows = await settings.ListAsync(s => s.Key == Key, cancellationToken).ConfigureAwait(false);
        var value = rows.Count > 0 ? Read(rows[0].ValueJson) : ProfilerSettings.From(options.Value);
        cache.Set(value, clock.UtcNow);
        return value;
    }

    /// <summary>Stores the thresholds.</summary>
    /// <param name="value">The thresholds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SaveAsync(ProfilerSettings value, CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(s => s.Key == Key, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : new ObservabilitySetting { Key = Key };
        row.ValueJson = JsonSerializer.Serialize(value);
        row.UpdatedAt = clock.UtcNow;
        if (rows.Count > 0)
        {
            settings.Update(row);
        }
        else
        {
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cache.Clear();
    }

    private ProfilerSettings Read(string json) => JsonSerializer.Deserialize<ProfilerSettings>(json) ?? ProfilerSettings.From(options.Value);
}
