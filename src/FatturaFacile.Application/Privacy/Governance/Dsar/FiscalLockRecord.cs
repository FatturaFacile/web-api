// <copyright file="FiscalLockRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The rows of one table that a statutory retention duty protects from erasure.
/// </summary>
/// <param name="Table">The table.</param>
/// <param name="Module">The module code of the retention duty.</param>
/// <param name="Rows">The protected rows.</param>
/// <param name="RetentionEndsAt">The last day of the retention period.</param>
public sealed record FiscalLockRecord(string Table, string Module, int Rows, DateOnly RetentionEndsAt);
