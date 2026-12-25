// <copyright file="MatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The consolidation worksheet: accounts by entity and elimination phase.</summary>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The accounts.</param>
/// <param name="Totals">The totals by column key.</param>
public sealed record MatrixDto(IReadOnlyList<MatrixColumnDto> Columns, IReadOnlyList<MatrixRowDto> Rows, IReadOnlyDictionary<string, string> Totals);
