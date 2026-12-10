// <copyright file="ClmClauseTemplateFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// The filters of the clause template list.
/// </summary>
/// <param name="Category">The category to keep, or null.</param>
/// <param name="GoverningLaw">The governing law to keep, or null.</param>
/// <param name="IsOnerousArt1341">Whether to keep only onerous (true) or only ordinary (false) clauses, or null for both.</param>
/// <param name="Search">The text to look for in the code and the title, or null.</param>
/// <param name="ActiveOnly">Whether to leave out inactive templates (the default).</param>
public sealed record ClmClauseTemplateFilter(string? Category, string? GoverningLaw, bool? IsOnerousArt1341, string? Search, bool ActiveOnly = true);
