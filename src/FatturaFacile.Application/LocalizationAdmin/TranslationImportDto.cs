// <copyright file="TranslationImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome, or preview, of an import.</summary>
/// <param name="DryRun">Nothing was written.</param>
/// <param name="Created">The new overrides.</param>
/// <param name="Updated">The changed texts.</param>
/// <param name="Unchanged">The equal texts.</param>
/// <param name="Rejected">The refused texts.</param>
/// <param name="Blocked">The statutory texts.</param>
/// <param name="Rows">The texts.</param>
public sealed record TranslationImportDto(bool DryRun, int Created, int Updated, int Unchanged, int Rejected, int Blocked, IReadOnlyList<TranslationImportRowDto> Rows);
