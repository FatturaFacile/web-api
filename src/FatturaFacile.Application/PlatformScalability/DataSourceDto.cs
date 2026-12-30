// <copyright file="DataSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A dataset the user can read.</summary>
/// <param name="Key">The key.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Sortable">The sortable columns.</param>
/// <param name="Filterable">The filterable columns.</param>
/// <param name="Searchable">The searched columns.</param>
public sealed record DataSourceDto(string Key, IReadOnlyList<string> Columns, IReadOnlyList<string> Sortable, IReadOnlyList<string> Filterable, IReadOnlyList<string> Searchable);
