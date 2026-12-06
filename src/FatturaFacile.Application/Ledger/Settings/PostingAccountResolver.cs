// <copyright file="PostingAccountResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Finds the account that serves each posting role (Laravel "PostingAccountResolver"): first the account chosen in the ledger
/// settings, for the provision of unrealised gains also the one of the policy, then the account code of the tenant preferences.
/// </summary>
/// <param name="defaults">The default posting account repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="settings">The ledger settings repository.</param>
public sealed class PostingAccountResolver(
    IRepository<DefaultPostingAccount> defaults,
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerSetting> settings)
{
    /// <summary>
    /// The source of an account chosen in the ledger settings.
    /// </summary>
    public const string SettingsSource = "settings";

    /// <summary>
    /// The source of an account named by the tenant preferences.
    /// </summary>
    public const string PreferencesSource = "preferences";

    /// <summary>
    /// Resolves the account of every posting role.
    /// </summary>
    /// <param name="tenant">The tenant, whose preferences name the fallback accounts; <see langword="null"/> to skip them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution of every role, keyed by role.</returns>
    public async Task<IReadOnlyDictionary<string, ResolvedPostingAccount>> ResolveAllAsync(Tenant? tenant, CancellationToken cancellationToken)
    {
        var configured = (await defaults.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(d => d.Role, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().AccountId, StringComparer.Ordinal);
        var settingAccountId = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.FxUnrealisedGainProvisionAccountId;
        var preferenceCodes = PostingAccountRoles.All.ToDictionary(role => role, role => PreferenceCode(tenant, role), StringComparer.Ordinal);

        var ids = configured.Values.Concat(settingAccountId is { } id ? [id] : []).Distinct().ToList();
        var codes = preferenceCodes.Values.Where(c => c is not null).Select(c => c).Distinct(StringComparer.Ordinal).ToList();
        var found = ids.Count + codes.Count == 0
            ? []
            : await accounts.ListAsync(a => ids.Contains(a.Id) || (a.IsActive && codes.Contains(a.AccountCode)), cancellationToken).ConfigureAwait(false);

        var resolved = new Dictionary<string, ResolvedPostingAccount>(StringComparer.Ordinal);
        foreach (var role in PostingAccountRoles.All)
        {
            resolved[role] = Resolve(role, configured, settingAccountId, preferenceCodes[role], found);
        }

        return resolved;
    }

    private static ResolvedPostingAccount Resolve(
        string role,
        Dictionary<string, Guid> configured,
        Guid? settingAccountId,
        string? preferenceCode,
        IReadOnlyList<LedgerAccount> found)
    {
        if (configured.TryGetValue(role, out var configuredId) && found.FirstOrDefault(a => a.Id == configuredId) is { } chosen)
        {
            return new ResolvedPostingAccount(chosen, SettingsSource);
        }

        if (string.Equals(role, PostingAccountRoles.FxUnrealisedGainProvision, StringComparison.Ordinal)
            && settingAccountId is { } provisionId
            && found.FirstOrDefault(a => a.Id == provisionId) is { } provision)
        {
            return new ResolvedPostingAccount(provision, SettingsSource);
        }

        var preferred = preferenceCode is null
            ? null
            : found.FirstOrDefault(a => a.IsActive && string.Equals(a.AccountCode, preferenceCode, StringComparison.Ordinal));
        return preferred is null
            ? new ResolvedPostingAccount(Account: null, Source: null)
            : new ResolvedPostingAccount(preferred, PreferencesSource);
    }

    private static string? PreferenceCode(Tenant? tenant, string role)
    {
        if (tenant is null || PostingAccountRoles.PreferencePath(role) is not { } path)
        {
            return null;
        }

        var preferences = tenant.Preferences();
        if (!preferences.TryGetValue(path.Group, out var group) || !TryGetObject(group, path.Nested, out var nested))
        {
            return null;
        }

        var value = nested.TryGetProperty(path.Key, out var element) && element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static bool TryGetObject(JsonElement parent, string name, out JsonElement child)
    {
        child = default;
        return parent.ValueKind == JsonValueKind.Object
            && parent.TryGetProperty(name, out child)
            && child.ValueKind == JsonValueKind.Object;
    }
}
