// <copyright file="ErasedTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The rows of one table that an erasure anonymizes (or would anonymize, in a dry run).
/// </summary>
/// <param name="Table">The table.</param>
/// <param name="Rows">The rows.</param>
public sealed record ErasedTable(string Table, int Rows);
