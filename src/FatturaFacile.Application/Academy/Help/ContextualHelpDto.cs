// <copyright file="ContextualHelpDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Help;

/// <summary>
/// A help article with the language it was served in.
/// </summary>
/// <param name="Id">The article.</param>
/// <param name="RoutePattern">The route pattern.</param>
/// <param name="Locale">The locale actually served.</param>
/// <param name="Title">The title.</param>
/// <param name="BodyMarkdown">The body.</param>
/// <param name="FieldTooltips">The tooltips by field key.</param>
public sealed record ContextualHelpDto(
    Guid Id,
    string RoutePattern,
    string Locale,
    string Title,
    string BodyMarkdown,
    IReadOnlyDictionary<string, string> FieldTooltips);
