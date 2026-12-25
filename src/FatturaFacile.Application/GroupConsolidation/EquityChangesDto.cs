// <copyright file="EquityChangesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The statement of changes in consolidated equity.</summary>
/// <param name="Columns">The components.</param>
/// <param name="Rows">The movements.</param>
public sealed record EquityChangesDto(IReadOnlyList<EquityColumnDto> Columns, IReadOnlyList<EquityRowDto> Rows);
