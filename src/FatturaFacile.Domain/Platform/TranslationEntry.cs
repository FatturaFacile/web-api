// <copyright file="TranslationEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A translated string served to the clients by the backend-driven i18n (table "translations"). Global entries
/// (no tenant) are the defaults; a tenant may override a key with its own entry.
/// </summary>
public sealed class TranslationEntry : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The default group of an entry.
    /// </summary>
    public const string DefaultGroup = "messages";

    /// <summary>
    /// Initializes a new instance of the <see cref="TranslationEntry"/> class.
    /// </summary>
    /// <param name="locale">The locale.</param>
    /// <param name="group">The group, for example "validation" or "auth".</param>
    /// <param name="key">The key within the group.</param>
    /// <param name="value">The translated text.</param>
    public TranslationEntry(LocaleCode locale, string group, string key, string value)
    {
        ArgumentNullException.ThrowIfNull(locale);
        ArgumentException.ThrowIfNullOrWhiteSpace(group);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(value);
        Locale = locale.Value;
        Group = group.Trim();
        Key = key.Trim();
        Value = value;
    }

    private TranslationEntry()
    {
        Locale = string.Empty;
        Group = DefaultGroup;
        Key = string.Empty;
        Value = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the locale code, for example "it-CH".
    /// </summary>
    public string Locale { get; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public string Group { get; }

    /// <summary>
    /// Gets the key within the group.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the translated text.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the entry is locked against edits by tenants.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the key is deprecated.
    /// </summary>
    public bool IsDeprecated { get; private set; }

    /// <summary>
    /// Gets the module the key belongs to, when scoped.
    /// </summary>
    public string? ModuleScope { get; private set; }

    /// <summary>
    /// Gets the fully qualified key, "group.key".
    /// </summary>
    public string QualifiedKey => Group + "." + Key;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the translated text.
    /// </summary>
    /// <param name="value">The translated text.</param>
    /// <exception cref="InvalidOperationException">The entry is locked.</exception>
    public void ChangeValue(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (IsLocked)
        {
            throw new InvalidOperationException("The translation entry is locked.");
        }

        Value = value;
    }

    /// <summary>
    /// Locks or unlocks the entry.
    /// </summary>
    /// <param name="locked">Whether the entry is locked.</param>
    public void SetLocked(bool locked) => IsLocked = locked;

    /// <summary>
    /// Marks or unmarks the key as deprecated.
    /// </summary>
    /// <param name="deprecated">Whether the key is deprecated.</param>
    public void SetDeprecated(bool deprecated) => IsDeprecated = deprecated;

    /// <summary>
    /// Scopes the key to a module.
    /// </summary>
    /// <param name="moduleScope">The module key, or <see langword="null"/>.</param>
    public void ScopeToModule(string? moduleScope) =>
        ModuleScope = string.IsNullOrWhiteSpace(moduleScope) ? null : moduleScope.Trim();
}
