// <copyright file="TranslationOverrides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Writes the overrides of the active company; the caller saves the unit of work.</summary>
/// <param name="access">The caller.</param>
/// <param name="translations">The translations.</param>
public sealed class TranslationOverrides(LocalizationAccess access, IRepository<TranslationEntry> translations)
{
    /// <summary>Creates or changes overrides of one locale.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="values">The texts by "group.key".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SetAsync(LocaleCode locale, IReadOnlyDictionary<string, string> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        ArgumentNullException.ThrowIfNull(values);
        return SetCoreAsync(locale, values, cancellationToken);
    }

    private async Task SetCoreAsync(LocaleCode locale, IReadOnlyDictionary<string, string> values, CancellationToken cancellationToken)
    {
        Guid? tenantId = access.GetTenantId();
        var code = locale.Value;
        var stored = (await translations.ListAsync(t => t.TenantId == tenantId && t.Locale == code, cancellationToken).ConfigureAwait(false))
            .ToDictionary(t => t.QualifiedKey, StringComparer.Ordinal);
        foreach (var (key, value) in values)
        {
            if (stored.TryGetValue(key, out var entry))
            {
                entry.ChangeValue(value);
                translations.Update(entry);
                continue;
            }

            var separator = key.IndexOf('.', StringComparison.Ordinal);
            var created = new TranslationEntry(locale, key[..separator], key[(separator + 1)..], value);
            created.AssignTenant(tenantId);
            await translations.AddAsync(created, cancellationToken).ConfigureAwait(false);
        }
    }
}
