// <copyright file="TerminologyPresetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The preset applications of the active company.</summary>
/// <param name="access">The caller.</param>
/// <param name="applications">The applications.</param>
public sealed class TerminologyPresetStore(LocalizationAccess access, IRepository<AppliedTerminologyPreset> applications)
{
    /// <summary>Gets the texts supplied by a set of applications.</summary>
    /// <param name="active">The applications, oldest first.</param>
    /// <returns>The preset text by locale and key.</returns>
    public static IReadOnlyDictionary<(string Locale, string Key), string> Supplied(IEnumerable<AppliedTerminologyPreset> active)
    {
        ArgumentNullException.ThrowIfNull(active);
        var result = new Dictionary<(string, string), string>();
        foreach (var application in active)
        {
            if (TerminologyPresets.Find(application.VerticalCode) is not { } preset)
            {
                continue;
            }

            foreach (var (locale, keys) in Applied(application))
            {
                if (!preset.Dictionaries.TryGetValue(locale, out var texts))
                {
                    continue;
                }

                foreach (var key in keys.Where(texts.ContainsKey))
                {
                    result[(locale, key)] = texts[key];
                }
            }
        }

        return result;
    }

    /// <summary>Reads the applied keys of an application.</summary>
    /// <param name="application">The application.</param>
    /// <returns>The keys by locale.</returns>
    public static IReadOnlyDictionary<string, List<string>> Applied(AppliedTerminologyPreset application)
    {
        ArgumentNullException.ThrowIfNull(application);
        return JsonSerializer.Deserialize<SortedDictionary<string, List<string>>>(application.AppliedJson) ?? [with(StringComparer.Ordinal)];
    }

    /// <summary>Reads the manual texts an application replaced.</summary>
    /// <param name="application">The application.</param>
    /// <returns>The texts by locale and key.</returns>
    public static IReadOnlyDictionary<string, Dictionary<string, string>> Overwritten(AppliedTerminologyPreset application)
    {
        ArgumentNullException.ThrowIfNull(application);
        return JsonSerializer.Deserialize<SortedDictionary<string, Dictionary<string, string>>>(application.OverwrittenJson) ?? [with(StringComparer.Ordinal)];
    }

    /// <summary>Lists the active applications, oldest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The applications.</returns>
    public async Task<IReadOnlyList<AppliedTerminologyPreset>> ActiveAsync(CancellationToken cancellationToken)
    {
        Guid? tenantId = access.GetTenantId();
        var found = await applications.ListAsync(a => a.TenantId == tenantId && a.RolledBackAt == null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(a => a.AppliedAt).ThenBy(a => a.Id)];
    }

    /// <summary>Gets the texts supplied by the active applications.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preset text by locale and key; the latest application wins.</returns>
    public async Task<IReadOnlyDictionary<(string Locale, string Key), string>> SuppliedAsync(CancellationToken cancellationToken) =>
        Supplied(await ActiveAsync(cancellationToken).ConfigureAwait(false));

    /// <summary>Records a new application.</summary>
    /// <param name="application">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(AppliedTerminologyPreset application, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        application.AssignTenant(access.GetTenantId());
        return applications.AddAsync(application, cancellationToken);
    }

    /// <summary>Marks an application as rolled back.</summary>
    /// <param name="application">The application.</param>
    /// <param name="at">The moment.</param>
    public void Close(AppliedTerminologyPreset application, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(application);
        application.RolledBackAt = at;
        application.RolledBackByUserId = access.GetUserId();
        applications.Update(application);
    }
}
