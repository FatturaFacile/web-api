// <copyright file="BulkQualityRuleSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The effective quality rules of one entity: the catalog defaults overlaid with the saved settings.</summary>
public sealed class BulkQualityRuleSet
{
    /// <summary>The normalizer rule type.</summary>
    public const string Normalization = "normalization";

    /// <summary>The integrity check rule type.</summary>
    public const string Integrity = "integrity";

    /// <summary>The duplicate key rule type.</summary>
    public const string Deduplication = "deduplication";

    /// <summary>The severity that only informs.</summary>
    public const string Info = "info";

    private static readonly Dictionary<BulkFieldType, string> TypeChecks = new()
    {
        [BulkFieldType.Phone] = "invalid_phone",
        [BulkFieldType.PostalCode] = "invalid_postal_code",
        [BulkFieldType.Lookup] = "orphan_reference",
        [BulkFieldType.Iban] = "invalid_iban",
        [BulkFieldType.Vat] = "invalid_vat",
        [BulkFieldType.FiscalCode] = "invalid_fiscal_code",
    };

    private readonly Dictionary<(string Type, string Code), BulkRuleSetting> _rules;

    private BulkQualityRuleSet(Dictionary<(string Type, string Code), BulkRuleSetting> rules)
    {
        _rules = rules;
    }

    /// <summary>Gets the rules in catalog order.</summary>
    public IEnumerable<((string Type, string Code) Key, BulkRuleSetting Setting)> All => _rules.Select(p => (p.Key, p.Value));

    /// <summary>Gets a rule.</summary>
    /// <param name="type">The rule type.</param>
    /// <param name="code">The rule code.</param>
    /// <returns>The setting.</returns>
    public BulkRuleSetting this[string type, string code] => _rules[(type, code)];

    /// <summary>Builds the rules of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="saved">The saved settings by rule.</param>
    /// <returns>The rules; settings of unknown rules are ignored.</returns>
    public static BulkQualityRuleSet For(BulkEntityDefinition entity, IReadOnlyDictionary<(string Type, string Code), BulkRuleSetting>? saved = null)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var types = entity.Fields.Select(f => f.Type).ToHashSet();
        var rules = new Dictionary<(string Type, string Code), BulkRuleSetting>();
        foreach (var (code, applies) in BulkQualityCatalog.Normalizers)
        {
            if (applies.Any(types.Contains))
            {
                rules[(Normalization, code)] = new BulkRuleSetting(Enabled: true, Info);
            }
        }

        foreach (var code in entity.QualityChecks.Concat(entity.Fields.Select(f => TypeChecks.GetValueOrDefault(f.Type)).OfType<string>()))
        {
            rules[(Integrity, code)] = new BulkRuleSetting(Enabled: true, BulkQualityCatalog.Severity(code));
        }

        foreach (var key in entity.DedupeKeys.Keys)
        {
            rules[(Deduplication, "dedupe_" + key)] = new BulkRuleSetting(Enabled: true, Info);
        }

        foreach (var (key, setting) in saved ?? new Dictionary<(string Type, string Code), BulkRuleSetting>())
        {
            if (rules.ContainsKey(key))
            {
                rules[key] = setting;
            }
        }

        return new BulkQualityRuleSet(rules);
    }

    /// <summary>Lists the enabled normalizers.</summary>
    /// <returns>The codes.</returns>
    public IReadOnlyList<string> Normalizers() =>
        [.. _rules.Where(p => p.Value.Enabled && string.Equals(p.Key.Type, Normalization, StringComparison.Ordinal)).Select(p => p.Key.Code)];

    /// <summary>Tells whether the catalog has a rule.</summary>
    /// <param name="type">The rule type.</param>
    /// <param name="code">The rule code.</param>
    /// <returns>The answer.</returns>
    public bool Knows(string type, string code) => _rules.ContainsKey((type, code));

    /// <summary>Tells whether a rule runs; rules outside the catalog of the entity do.</summary>
    /// <param name="type">The rule type.</param>
    /// <param name="code">The rule code.</param>
    /// <returns>The answer.</returns>
    public bool IsEnabled(string type, string code) => !_rules.TryGetValue((type, code), out var rule) || rule.Enabled;

    /// <summary>Gets the severity of an integrity check.</summary>
    /// <param name="code">The check code.</param>
    /// <returns>The severity.</returns>
    public string Severity(string code) => _rules.TryGetValue((Integrity, code), out var rule) ? rule.Severity : BulkQualityCatalog.Severity(code);
}
