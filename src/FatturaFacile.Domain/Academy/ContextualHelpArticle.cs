// <copyright file="ContextualHelpArticle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The help of one ERP screen in one language, with the tooltips of its fields. Shared articles have no tenant.
/// </summary>
public sealed class ContextualHelpArticle : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>The maximum length of the route pattern.</summary>
    public const int RoutePatternMaxLength = 160;

    /// <summary>The maximum length of the locale.</summary>
    public const int LocaleMaxLength = 5;

    /// <summary>The maximum length of the title.</summary>
    public const int TitleMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContextualHelpArticle"/> class.
    /// </summary>
    /// <param name="routePattern">The route pattern, with ":name" for a variable segment and a trailing "*" for any rest.</param>
    /// <param name="locale">The content locale.</param>
    public ContextualHelpArticle(string routePattern, string locale)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(routePattern);
        ArgumentException.ThrowIfNullOrWhiteSpace(locale);
        RoutePattern = routePattern;
        Locale = locale;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the route pattern.</summary>
    public string RoutePattern { get; }

    /// <summary>Gets the content locale.</summary>
    public string Locale { get; }

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Gets the body in Markdown.</summary>
    public string BodyMarkdown { get; private set; } = string.Empty;

    /// <summary>Gets the tooltips by field key.</summary>
    public IReadOnlyDictionary<string, string> FieldTooltipsJson { get; private set; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Writes the article.</summary>
    /// <param name="title">The title.</param>
    /// <param name="bodyMarkdown">The body.</param>
    /// <param name="fieldTooltips">The tooltips by field key.</param>
    public void Write(string title, string bodyMarkdown, IReadOnlyDictionary<string, string> fieldTooltips)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(bodyMarkdown);
        ArgumentNullException.ThrowIfNull(fieldTooltips);
        Title = title;
        BodyMarkdown = bodyMarkdown;
        FieldTooltipsJson = new Dictionary<string, string>(fieldTooltips, StringComparer.Ordinal);
    }
}
