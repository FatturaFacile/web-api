// <copyright file="ChartTemplateListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// The chart templates that can be imported, with the localized UI copy of the import screen.
/// </summary>
/// <param name="Templates">The templates.</param>
/// <param name="UiCopy">The localized labels.</param>
public sealed record ChartTemplateListDto(IReadOnlyList<ChartTemplateSummaryDto> Templates, IReadOnlyDictionary<string, string> UiCopy);
