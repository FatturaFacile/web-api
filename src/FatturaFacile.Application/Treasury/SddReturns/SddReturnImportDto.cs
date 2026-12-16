// <copyright file="SddReturnImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>The result of the import of a pain.002 report.</summary>
/// <param name="Processed">The returns recorded.</param>
/// <param name="AlreadyProcessed">The returns that were recorded before.</param>
/// <param name="Unmatched">The end-to-end identifiers that match no debit.</param>
/// <param name="Events">The returns recorded by this import.</param>
public sealed record SddReturnImportDto(int Processed, int AlreadyProcessed, IReadOnlyList<string> Unmatched, IReadOnlyList<SddReturnEventDto> Events);
