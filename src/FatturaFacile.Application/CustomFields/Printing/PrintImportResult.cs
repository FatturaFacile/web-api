// <copyright file="PrintImportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The outcome of an import.</summary>
/// <param name="Status">created, skipped or replaced.</param>
/// <param name="Template">The template.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record PrintImportResult(string Status, PrintTemplateDto Template, IReadOnlyList<PrintImportWarning> Warnings);
