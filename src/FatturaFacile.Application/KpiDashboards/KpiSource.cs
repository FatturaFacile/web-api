// <copyright file="KpiSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The documents of a drill-down before paging.</summary>
/// <param name="Columns">The columns.</param>
/// <param name="Route">The application route.</param>
/// <param name="Rows">The records.</param>
public sealed record KpiSource(IReadOnlyList<string> Columns, string Route, IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows);
