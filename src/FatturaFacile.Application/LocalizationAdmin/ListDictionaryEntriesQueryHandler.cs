// <copyright file="ListDictionaryEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ListDictionaryEntriesQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="dictionaries">The dictionaries.</param>
/// <param name="engine">The override engine.</param>
/// <param name="presets">The preset applications.</param>
public sealed class ListDictionaryEntriesQueryHandler(LocalizationAccess access, TranslationDictionaries dictionaries, OverrideEngine engine, TerminologyPresetStore presets)
    : IRequestHandler<ListDictionaryEntriesQuery, DictionaryEntryPageDto>
{
    /// <inheritdoc/>
    public Task<DictionaryEntryPageDto> Handle(ListDictionaryEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Contains(string? text, string search) => text?.Contains(search, StringComparison.OrdinalIgnoreCase) == true;

    private async Task<DictionaryEntryPageDto> HandleCoreAsync(ListDictionaryEntriesQuery request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var locales = CustomizerLocales.Find(request.Locale) is { } only ? [only] : LocaleCode.Supported;
        var system = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        var effective = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        foreach (var locale in locales)
        {
            system[locale.Value] = await dictionaries.SystemAsync(locale, cancellationToken).ConfigureAwait(false);
            effective[locale.Value] = await dictionaries.EffectiveAsync(locale, cancellationToken).ConfigureAwait(false);
        }

        var english = await dictionaries.SystemAsync(LocaleCode.English, cancellationToken).ConfigureAwait(false);
        var locked = await dictionaries.LockedKeysAsync(cancellationToken).ConfigureAwait(false);
        var rows = (await engine.TenantRowsAsync(cancellationToken).ConfigureAwait(false))
            .Select(r => (r.Locale, r.QualifiedKey, r.Value))
            .ToDictionary(r => (r.Locale, r.QualifiedKey), r => r.Value);
        var preset = await presets.SuppliedAsync(cancellationToken).ConfigureAwait(false);

        bool Changed(string locale, string key) =>
            !string.Equals(effective[locale].GetValueOrDefault(key), system[locale].GetValueOrDefault(key), StringComparison.Ordinal);

        var keys = english.Keys.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(request.Key))
        {
            keys = keys.Where(k => string.Equals(k, request.Key, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(request.ModuleScope))
        {
            keys = keys.Where(k => string.Equals(OverrideModules.Of(k), request.ModuleScope, StringComparison.OrdinalIgnoreCase));
        }

        if (request.Search?.Trim() is { Length: > 0 } search)
        {
            keys = keys.Where(k => Contains(k, search)
                || locales.Any(l => Contains(system[l.Value].GetValueOrDefault(k), search) || Contains(effective[l.Value].GetValueOrDefault(k), search)));
        }

        if (request.OverriddenOnly)
        {
            keys = keys.Where(k => locales.Any(l => rows.ContainsKey((l.Value, k))));
        }

        if (request.FiscalProtected)
        {
            keys = keys.Where(k => TranslationProtection.Decide(k, locked.Contains(k)).Mode is not null);
        }

        var matching = keys.Order(StringComparer.Ordinal).ToList();
        var page = matching.Skip((request.Page - 1) * request.PerPage).Take(request.PerPage).Select(key =>
        {
            var texts = new Dictionary<string, DictionaryEntryLocaleDto>(StringComparer.Ordinal);
            foreach (var locale in locales.Select(l => l.Value))
            {
                var changed = Changed(locale, key);
                var origin = "system";
                if (rows.TryGetValue((locale, key), out var stored))
                {
                    origin = preset.TryGetValue((locale, key), out var supplied) && string.Equals(supplied, stored, StringComparison.Ordinal) ? "preset" : "override";
                }

                var value = effective[locale].GetValueOrDefault(key);
                texts[locale] = new DictionaryEntryLocaleDto(system[locale].GetValueOrDefault(key), changed ? value : null, value, changed, origin);
            }

            var protection = TranslationProtection.Decide(key, locked.Contains(key));
            return new DictionaryEntryDto(
                key,
                OverrideModules.Of(key),
                protection.Mode is not null,
                protection.Mode,
                protection.ReasonKey,
                PlaceholderValidator.Extract(english[key]),
                texts.Values.Any(t => t.IsOverridden),
                texts);
        }).ToList();

        return new DictionaryEntryPageDto(
            page,
            matching.Count,
            request.Page,
            request.PerPage,
            Math.Max(1, (int)Math.Ceiling(matching.Count / (double)request.PerPage)),
            [.. english.Keys.Select(OverrideModules.Of).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)],
            [.. LocaleCode.Supported.Select(l => l.Value)]);
    }
}
