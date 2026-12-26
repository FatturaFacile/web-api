// <copyright file="BiQueryResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The rows of a query.</summary>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The rows, by column key.</param>
/// <param name="Meta">How the result was cut.</param>
public sealed record BiQueryResultDto(
    IReadOnlyList<BiQueryColumnDto> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows,
    BiQueryMetaDto Meta);
