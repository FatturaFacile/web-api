// <copyright file="TenantArchiveTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// One table of the data file of an archive.
/// </summary>
/// <param name="Columns">The columns of the rows, in the order of the cells.</param>
/// <param name="Rows">The rows; each one is a JSON array with one cell per column.</param>
public sealed record TenantArchiveTable(IReadOnlyList<string> Columns, IReadOnlyList<JsonElement> Rows);
