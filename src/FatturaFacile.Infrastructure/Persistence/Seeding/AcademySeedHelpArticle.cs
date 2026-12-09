// <copyright file="AcademySeedHelpArticle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// A seeded help article.
/// </summary>
/// <param name="RoutePattern">The route pattern.</param>
/// <param name="Locale">The locale.</param>
/// <param name="Title">The title.</param>
/// <param name="BodyMarkdown">The body.</param>
/// <param name="FieldTooltips">The tooltips by field key.</param>
public sealed record AcademySeedHelpArticle(
    string RoutePattern,
    string Locale,
    string Title,
    string BodyMarkdown,
    IReadOnlyDictionary<string, string> FieldTooltips);
