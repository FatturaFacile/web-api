// <copyright file="OverrideEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Checks, writes and announces the company texts; the caller saves the unit of work.</summary>
/// <param name="access">The caller.</param>
/// <param name="dictionaries">The dictionaries.</param>
/// <param name="translations">The translations.</param>
/// <param name="publisher">The realtime publisher.</param>
public sealed class OverrideEngine(LocalizationAccess access, TranslationDictionaries dictionaries, IRepository<TranslationEntry> translations, IRealtimePublisher publisher)
{
    private const int MaxPublishedKeys = 200;

    /// <summary>Throws the refusal of a batch with rejected texts.</summary>
    /// <param name="rejected">The rejected texts.</param>
    /// <returns>The exception: 403 when a statutory text is involved, otherwise 422.</returns>
    public static DomainException Refusal(IReadOnlyList<OverrideVerdict> rejected)
    {
        ArgumentNullException.ThrowIfNull(rejected);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["rejected"] = rejected };
        return rejected.Any(r => string.Equals(r.Reason, "fiscal_protected", StringComparison.Ordinal))
            ? new ForbiddenAccessException("fiscal_protected", "A statutory text cannot be customised.", parameters)
            : new BusinessRuleViolationException("translations_rejected", "Some texts were refused.", parameters);
    }

    /// <summary>Checks texts against the system dictionary, the placeholders and the fiscal protection.</summary>
    /// <param name="items">The texts.</param>
    /// <param name="acknowledged">Whether the fiscal warning was acknowledged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One verdict per text.</returns>
    public Task<IReadOnlyList<OverrideVerdict>> ValidateAsync(IReadOnlyList<OverrideItem> items, bool acknowledged, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ValidateCoreAsync(items, acknowledged, cancellationToken);
    }

    /// <summary>Gets the company rows of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<TranslationEntry>> TenantRowsAsync(CancellationToken cancellationToken)
    {
        Guid? tenantId = access.GetTenantId();
        return translations.ListAsync(t => t.TenantId == tenantId, cancellationToken);
    }

    /// <summary>Writes accepted texts; a text equal to the system text removes the company text.</summary>
    /// <param name="verdicts">The accepted texts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The written and the removed (locale, key) pairs.</returns>
    public Task<(IReadOnlyList<(string Locale, string Key)> Saved, IReadOnlyList<(string Locale, string Key)> Reset)> ApplyAsync(IEnumerable<OverrideVerdict> verdicts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(verdicts);
        return ApplyCoreAsync(verdicts, cancellationToken);
    }

    /// <summary>Removes company texts.</summary>
    /// <param name="rows">The rows.</param>
    public void Remove(IEnumerable<TranslationEntry> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        foreach (var row in rows)
        {
            translations.Remove(row);
        }
    }

    /// <summary>Computes the new bundle versions and tells the connected clients; call after saving.</summary>
    /// <param name="locales">The changed locales.</param>
    /// <param name="keys">The changed keys.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bundle versions by locale.</returns>
    public async Task<IReadOnlyDictionary<string, OverrideBundleDto>> PublishAsync(IEnumerable<string> locales, IEnumerable<string> keys, CancellationToken cancellationToken)
    {
        var bundles = new SortedDictionary<string, OverrideBundleDto>(StringComparer.Ordinal);
        foreach (var code in locales.Distinct(StringComparer.Ordinal))
        {
            var effective = await dictionaries.EffectiveAsync(LocaleCode.Parse(code), cancellationToken).ConfigureAwait(false);
            var hash = BundleVersions.Hash(effective);
            bundles[code] = new OverrideBundleDto(hash, $"\"{hash}\"");
        }

        if (bundles.Count == 0)
        {
            return bundles;
        }

        var changed = keys.Distinct(StringComparer.Ordinal).ToList();
        await publisher.PublishTranslationsUpdatedAsync(
            access.GetTenantId(),
            new TranslationsUpdatedEvent(
                [.. bundles.Keys],
                [.. changed.Take(MaxPublishedKeys)],
                changed.Count > MaxPublishedKeys,
                ETags: bundles.ToDictionary(b => b.Key, b => b.Value.Etag, StringComparer.Ordinal),
                VersionHashes: bundles.ToDictionary(b => b.Key, b => b.Value.VersionHash, StringComparer.Ordinal)),
            cancellationToken).ConfigureAwait(false);
        return bundles;
    }

    private static OverrideVerdict Reject(string key, string locale, string value, string reason, ProtectionDecision protection, string? defaultValue, IReadOnlyList<string> errors) =>
        new(key, locale, value, OverrideVerdict.Rejected, reason, errors, protection.Mode, protection.ReasonKey, OverrideModules.Of(key), defaultValue);

    private static OverrideVerdict Check(string key, string locale, string value, string? system, bool isLocked, bool acknowledged)
    {
        var none = new ProtectionDecision(Mode: null, ReasonKey: null);
        if (!TranslationKeys.IsValid(key))
        {
            return Reject(key, locale, value, "invalid_key", none, defaultValue: null, []);
        }

        if (system is null)
        {
            return Reject(key, locale, value, "unknown_key", none, defaultValue: null, []);
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            return Reject(key, locale, value, "empty_value", none, system, []);
        }

        if (value.Length > TranslationKeys.ValueMaxLength)
        {
            return Reject(key, locale, value, "too_long", none, system, []);
        }

        var protection = TranslationProtection.Decide(key, isLocked);
        if (protection.Blocks)
        {
            return Reject(key, locale, value, "fiscal_protected", protection, system, []);
        }

        if (protection.NeedsAcknowledgement && !acknowledged)
        {
            return Reject(key, locale, value, "fiscal_acknowledgement_required", protection, system, []);
        }

        var errors = PlaceholderValidator.Validate(system, value);
        return errors.Count > 0
            ? Reject(key, locale, value, "invalid_placeholders", protection, system, errors)
            : Accept(key, locale, value, protection, system);
    }

    private static OverrideVerdict Accept(string key, string locale, string value, ProtectionDecision protection, string system)
    {
        var status = protection.Mode is null ? OverrideVerdict.Valid : OverrideVerdict.Warning;
        return new OverrideVerdict(key, locale, value, status, Reason: null, [], protection.Mode, protection.ReasonKey, OverrideModules.Of(key), system);
    }

    private async Task<IReadOnlyList<OverrideVerdict>> ValidateCoreAsync(IReadOnlyList<OverrideItem> items, bool acknowledged, CancellationToken cancellationToken)
    {
        var locked = await dictionaries.LockedKeysAsync(cancellationToken).ConfigureAwait(false);
        var systems = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        var verdicts = new List<OverrideVerdict>(items.Count);
        foreach (var item in items)
        {
            var key = item.ResourceKey ?? string.Empty;
            var value = item.Value ?? string.Empty;
            var locale = CustomizerLocales.Find(item.LocaleCode);
            if (locale is null)
            {
                verdicts.Add(Reject(key, item.LocaleCode ?? string.Empty, value, "unsupported_locale", new ProtectionDecision(Mode: null, ReasonKey: null), defaultValue: null, []));
                continue;
            }

            if (!systems.TryGetValue(locale.Value, out var system))
            {
                system = await dictionaries.SystemAsync(locale, cancellationToken).ConfigureAwait(false);
                systems[locale.Value] = system;
            }

            verdicts.Add(Check(key, locale.Value, value, system.GetValueOrDefault(key), locked.Contains(key), acknowledged));
        }

        return verdicts;
    }

    private async Task<(IReadOnlyList<(string Locale, string Key)> Saved, IReadOnlyList<(string Locale, string Key)> Reset)> ApplyCoreAsync(IEnumerable<OverrideVerdict> verdicts, CancellationToken cancellationToken)
    {
        Guid? tenantId = access.GetTenantId();
        var stored = (await TenantRowsAsync(cancellationToken).ConfigureAwait(false))
            .ToDictionary(t => (t.Locale, t.QualifiedKey));
        var saved = new List<(string, string)>();
        var reset = new List<(string, string)>();
        foreach (var verdict in verdicts.GroupBy(v => (v.LocaleCode, v.ResourceKey)).Select(g => g.Last()))
        {
            var pair = (verdict.LocaleCode, verdict.ResourceKey);
            var exists = stored.TryGetValue(pair, out var entry);
            if (string.Equals(verdict.Value, verdict.DefaultSystemValue, StringComparison.Ordinal))
            {
                if (exists)
                {
                    translations.Remove(entry!);
                    reset.Add(pair);
                }
            }
            else if (!exists)
            {
                var separator = verdict.ResourceKey.IndexOf('.', StringComparison.Ordinal);
                var created = new TranslationEntry(LocaleCode.Parse(verdict.LocaleCode), verdict.ResourceKey[..separator], verdict.ResourceKey[(separator + 1)..], verdict.Value);
                created.AssignTenant(tenantId);
                await translations.AddAsync(created, cancellationToken).ConfigureAwait(false);
                saved.Add(pair);
            }
            else if (!string.Equals(entry!.Value, verdict.Value, StringComparison.Ordinal))
            {
                entry.ChangeValue(verdict.Value);
                translations.Update(entry);
                saved.Add(pair);
            }
        }

        return (saved, reset);
    }
}
