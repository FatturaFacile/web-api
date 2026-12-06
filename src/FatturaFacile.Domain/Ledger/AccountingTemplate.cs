// <copyright file="AccountingTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A parametric journal template, a "causale contabile" (table "accounting_templates", Laravel "AccountingTemplate"): the
/// lines of a journal whose accounts and amounts the user fills. A system template is global (no tenant) and read-only; a tenant
/// adds its own.
/// </summary>
/// <param name="code">The code of the template.</param>
public sealed class AccountingTemplate(string code) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    private const string FallbackLocale = "en";

    private static readonly char[] LocaleSeparators = ['-', '_'];

    private static readonly JsonSerializerOptions StoredJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code of the template.
    /// </summary>
    public string Code { get; private set; } = Validate(code);

    /// <summary>
    /// Gets the category.
    /// </summary>
    public string Category { get; private set; } = AccountingTemplateRules.DefaultCategory;

    /// <summary>
    /// Gets the journal type.
    /// </summary>
    public string JournalType { get; private set; } = AccountingTemplateRules.DefaultJournalType;

    /// <summary>
    /// Gets the ledger the posting goes to.
    /// </summary>
    public string LedgerType { get; private set; } = AccountingTemplateRules.DefaultLedgerType;

    /// <summary>
    /// Gets the names by locale as stored JSON.
    /// </summary>
    public string NamesJson { get; private set; } = "{}";

    /// <summary>
    /// Gets the descriptions by locale as stored JSON, when any.
    /// </summary>
    public string? DescriptionsJson { get; private set; }

    /// <summary>
    /// Gets the parameters as stored JSON.
    /// </summary>
    public string ParametersJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the lines as stored JSON.
    /// </summary>
    public string LinesJson { get; private set; } = "[]";

    /// <summary>
    /// Gets a value indicating whether the template ships with the product (global and read-only).
    /// </summary>
    public bool IsSystem { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the template is offered.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the names by locale.
    /// </summary>
    public IReadOnlyDictionary<string, string> Names =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(NamesJson, StoredJson) ?? [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the descriptions by locale, or <see langword="null"/> when the template has none.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Descriptions =>
        DescriptionsJson is null ? null : JsonSerializer.Deserialize<Dictionary<string, string?>>(DescriptionsJson, StoredJson);

    /// <summary>
    /// Gets the parameters.
    /// </summary>
    public IReadOnlyList<AccountingTemplateParameter> Parameters =>
        JsonSerializer.Deserialize<List<AccountingTemplateParameter>>(ParametersJson, StoredJson) ?? [];

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public IReadOnlyList<AccountingTemplateLine> Lines =>
        JsonSerializer.Deserialize<List<AccountingTemplateLine>>(LinesJson, StoredJson) ?? [];

    /// <summary>
    /// Gets a value indicating whether a line taxes the amount, so that the user must give a tax rate.
    /// </summary>
    public bool HasRate => Parameters.Any(p => string.Equals(p.Type, AccountingTemplateRules.RateParameter, StringComparison.Ordinal));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces every editable attribute of the template.
    /// </summary>
    /// <param name="values">The attributes.</param>
    /// <exception cref="ArgumentException">An attribute is outside the vocabulary of the templates.</exception>
    public void Apply(AccountingTemplateValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var newCode = Validate(values.Code);
        EnsureIn(values.Category, AccountingTemplateRules.Categories, nameof(values));
        EnsureIn(values.JournalType, AccountingTemplateRules.JournalTypes, nameof(values));
        EnsureIn(values.LedgerType, AccountingTemplateRules.LedgerTypes, nameof(values));
        EnsureNames(values.Names);
        EnsureParameters(values.Parameters);
        EnsureLines(values.Lines);

        Code = newCode;
        Category = values.Category;
        JournalType = values.JournalType;
        LedgerType = values.LedgerType;
        NamesJson = JsonSerializer.Serialize(values.Names, StoredJson);
        DescriptionsJson = values.Descriptions is null ? null : JsonSerializer.Serialize(values.Descriptions, StoredJson);
        ParametersJson = JsonSerializer.Serialize(values.Parameters, StoredJson);
        LinesJson = JsonSerializer.Serialize(values.Lines, StoredJson);
        IsActive = values.IsActive;
    }

    /// <summary>
    /// Marks the template as a system template: global, shipped with the product and read-only.
    /// </summary>
    public void MarkSystem() => IsSystem = true;

    /// <summary>
    /// Gets the name in a locale, falling back to English, to the first name and to the code.
    /// </summary>
    /// <param name="locale">The locale (the language part is used).</param>
    /// <returns>The name.</returns>
    public string LocalizedName(string locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        var names = Names;
        var optional = names.ToDictionary(pair => pair.Key, pair => (string?)pair.Value, StringComparer.Ordinal);
        return Pick(optional, locale) ?? names.Values.FirstOrDefault() ?? Code;
    }

    /// <summary>
    /// Gets the description in a locale, falling back to English.
    /// </summary>
    /// <param name="locale">The locale (the language part is used).</param>
    /// <returns>The description, or <see langword="null"/> when there is none.</returns>
    public string? LocalizedDescription(string locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return Descriptions is { } descriptions ? Pick(descriptions, locale) : null;
    }

    private static string Validate(string? value)
    {
        var trimmed = CatalogText.Required(value, AccountingTemplateRules.CodeMaxLength, nameof(value));
        return AccountingTemplateRules.IsCode(trimmed)
            ? trimmed
            : throw new ArgumentException("The template code accepts capital letters, digits, underscores and hyphens.", nameof(value));
    }

    private static string? Pick(IReadOnlyDictionary<string, string?> values, string locale)
    {
        var language = locale.Split(LocaleSeparators)[0].ToLowerInvariant();
        return values.TryGetValue(language, out var exact) && exact is not null
            ? exact
            : values.GetValueOrDefault(FallbackLocale);
    }

    private static void EnsureIn(string value, IReadOnlyList<string> allowed, string parameterName)
    {
        if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            throw new ArgumentException("The value is not accepted.", parameterName);
        }
    }

    private static void EnsureNames(IReadOnlyDictionary<string, string> names)
    {
        foreach (var locale in AccountingTemplateRules.NameLocales)
        {
            _ = CatalogText.Required(names.TryGetValue(locale, out var name) ? name : null, AccountingTemplateRules.NameMaxLength, nameof(names));
        }
    }

    private static void EnsureParameters(IReadOnlyList<AccountingTemplateParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (!AccountingTemplateRules.IsParameterKey(parameter.Key) || parameter.Key.Length > AccountingTemplateRules.ParameterKeyMaxLength)
            {
                throw new ArgumentException("A parameter key starts with a lowercase letter and holds lowercase letters, digits and underscores.", nameof(parameters));
            }

            EnsureIn(parameter.Type, AccountingTemplateRules.ParameterTypes, nameof(parameters));
        }
    }

    private static void EnsureLines(IReadOnlyList<AccountingTemplateLine> lines)
    {
        if (lines.Count < AccountingTemplateRules.MinLines)
        {
            throw new ArgumentException("A template needs at least two lines.", nameof(lines));
        }

        foreach (var line in lines)
        {
            _ = CatalogText.Required(line.Account, AccountingTemplateRules.LineAccountMaxLength, nameof(lines));
            _ = CatalogText.Optional(line.Description, AccountingTemplateRules.NameMaxLength, nameof(lines));
            EnsureIn(line.Side, AccountingTemplateRules.Sides, nameof(lines));
            EnsureIn(line.Amount, AccountingTemplateRules.AmountKinds, nameof(lines));
        }
    }
}
