// <copyright file="ChartTemplateImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// The outcome of a chart template import.
/// </summary>
/// <param name="Template">The key of the imported template.</param>
/// <param name="Created">The number of accounts created.</param>
/// <param name="Skipped">The number of accounts skipped because their code already exists.</param>
/// <param name="MappingsCreated">The number of default mappings created.</param>
public sealed record ChartTemplateImportDto(string Template, int Created, int Skipped, int MappingsCreated);
