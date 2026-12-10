// <copyright file="ClmClauseTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// A reusable clause of the contract library (table "clm_clause_templates"): a company template, or a global one (no tenant)
/// that every company can use but not change.
/// </summary>
public sealed class ClmClauseTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Longest code.</summary>
    public const int CodeMaxLength = 64;

    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClmClauseTemplate"/> class.
    /// </summary>
    /// <param name="values">The content of the template.</param>
    public ClmClauseTemplate(ClmClauseTemplateValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Code = string.Empty;
        Category = string.Empty;
        Title = string.Empty;
        Body = string.Empty;
        GoverningLaw = string.Empty;
        Apply(values);
        Version = 1;
    }

    /// <summary>Initializes a new instance of the <see cref="ClmClauseTemplate"/> class for the persistence layer.</summary>
    private ClmClauseTemplate()
    {
        Code = string.Empty;
        Category = string.Empty;
        Title = string.Empty;
        Body = string.Empty;
        GoverningLaw = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the category.</summary>
    public string Category { get; private set; }

    /// <summary>Gets the title in the default language.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the titles per locale as a JSON object.</summary>
    public string? TitleTranslations { get; private set; }

    /// <summary>Gets the clause text in the default language.</summary>
    public string Body { get; private set; }

    /// <summary>Gets the clause texts per locale as a JSON object.</summary>
    public string? BodyTranslations { get; private set; }

    /// <summary>Gets a value indicating whether the clause is onerous under Articles 1341 and 1342 of the Italian Civil Code.</summary>
    public bool IsOnerousArt1341 { get; private set; }

    /// <summary>Gets the governing law.</summary>
    public string GoverningLaw { get; private set; }

    /// <summary>Gets the revision number; it grows with every change.</summary>
    public int Version { get; private set; }

    /// <summary>Gets a value indicating whether the clause can be used in new contracts.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the position in the library.</summary>
    public int SortOrder { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the content and raises the revision number.</summary>
    /// <param name="newValues">The new content.</param>
    public void Revise(ClmClauseTemplateValues newValues)
    {
        ArgumentNullException.ThrowIfNull(newValues);
        Apply(newValues);
        Version++;
    }

    private static string Known(string value, IReadOnlyList<string> allowed, string parameterName) =>
        allowed.Contains(value, StringComparer.Ordinal) ? value : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not accepted.");

    private void Apply(ClmClauseTemplateValues values)
    {
        Code = CatalogText.Required(values.Code, CodeMaxLength, nameof(values));
        Category = Known(values.Category, ClmClauseCategories.All, nameof(values));
        Title = CatalogText.Required(values.Title, TitleMaxLength, nameof(values));
        TitleTranslations = values.TitleTranslations;
        Body = CatalogText.Required(values.Body, int.MaxValue, nameof(values));
        BodyTranslations = values.BodyTranslations;
        IsOnerousArt1341 = values.IsOnerousArt1341;
        GoverningLaw = Known(values.GoverningLaw, ClmGoverningLaws.All, nameof(values));
        IsActive = values.IsActive;
        SortOrder = values.SortOrder;
    }
}
