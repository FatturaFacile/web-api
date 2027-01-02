// <copyright file="RegistryImportSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>The counts of an import.</summary>
/// <param name="Total">The rows.</param>
/// <param name="Valid">The rows without errors nor duplicates.</param>
/// <param name="Invalid">The rows with errors.</param>
/// <param name="Duplicates">The rows that may already be registered.</param>
/// <param name="Result">What the confirmation did, once confirmed.</param>
public sealed record RegistryImportSummaryDto(int Total, int Valid, int Invalid, int Duplicates, RegistryImportResultDto? Result = null);
