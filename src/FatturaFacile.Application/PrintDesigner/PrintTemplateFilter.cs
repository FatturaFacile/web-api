// <copyright file="PrintTemplateFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The query string of the lists of the print designer, as text so that the validator can reject a value of the wrong type.</summary>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="PageSize">The sheet format.</param>
/// <param name="Search">The text to look for.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 1 to 100.</param>
public sealed record PrintTemplateFilter(string? DocumentType, string? PageSize, string? Search, string? Page, string? PerPage);
