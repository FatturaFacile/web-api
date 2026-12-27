// <copyright file="IndexSuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>An index that could avoid a sequential scan.</summary>
/// <param name="Table">The table.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Reason">The reason code.</param>
/// <param name="Statement">The proposed statement.</param>
public sealed record IndexSuggestionDto(string Table, IReadOnlyList<string> Columns, string Reason, string Statement);
