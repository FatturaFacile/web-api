// <copyright file="PreservationSettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Finds the settings row of the preservation archive of the company and reads the years kept per class.</summary>
/// <param name="settings">The settings.</param>
public sealed class PreservationSettingsStore(IRepository<PreservationSetting> settings)
{
    /// <summary>Reads the years kept per class from a row.</summary>
    /// <param name="setting">The row, or <see langword="null"/>.</param>
    /// <returns>The years by class; empty when nothing is set.</returns>
    public static IReadOnlyDictionary<string, int> YearsOf(PreservationSetting? setting)
    {
        var years = new Dictionary<string, int>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(setting?.RetentionYearsJson))
        {
            return years;
        }

        Dictionary<string, JsonElement>? stored;
        try
        {
            stored = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(setting.RetentionYearsJson);
        }
        catch (JsonException)
        {
            return years;
        }

        if (stored is null)
        {
            return years;
        }

        foreach (var (name, value) in stored)
        {
            if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) && number is >= PreservationRetention.MinYears and <= PreservationRetention.MaxYears)
            {
                years[name] = number;
            }
        }

        return years;
    }

    /// <summary>Writes the years kept per class as JSON.</summary>
    /// <param name="years">The years by class.</param>
    /// <returns>The JSON object, or <see langword="null"/> when there is no class.</returns>
    public static string? WriteYears(IReadOnlyDictionary<string, int> years)
    {
        ArgumentNullException.ThrowIfNull(years);
        return years.Count == 0 ? null : JsonSerializer.Serialize(new SortedDictionary<string, int>(years.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal), StringComparer.Ordinal));
    }

    /// <summary>Finds the settings row of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> when the company never saved the settings.</returns>
    public async Task<PreservationSetting?> FindAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).FirstOrDefault();
    }

    /// <summary>Finds the settings row of the company or adds an empty one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public async Task<PreservationSetting> CurrentOrCreateAsync(CancellationToken cancellationToken)
    {
        if (await FindAsync(cancellationToken).ConfigureAwait(false) is { } found)
        {
            return found;
        }

        var created = new PreservationSetting();
        await settings.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
