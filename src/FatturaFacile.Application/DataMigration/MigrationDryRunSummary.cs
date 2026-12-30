// <copyright file="MigrationDryRunSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The result of a dry run.</summary>
/// <param name="TotalRows">The rows.</param>
/// <param name="ValidRows">The rows without problem.</param>
/// <param name="ErrorRows">The rows with problems.</param>
/// <param name="ErrorCount">The problems.</param>
/// <param name="EntityBreakdown">The rows by entity.</param>
/// <param name="FiscalChecksFailed">The failed fiscal and banking checks.</param>
/// <param name="ReferentialChecksFailed">The unknown or duplicate references.</param>
/// <param name="GlBalance">The balance of the opening entries.</param>
/// <param name="DryRunPassed">Whether the job can be committed.</param>
public sealed record MigrationDryRunSummary(
    int TotalRows,
    int ValidRows,
    int ErrorRows,
    int ErrorCount,
    IReadOnlyDictionary<string, int> EntityBreakdown,
    int FiscalChecksFailed,
    int ReferentialChecksFailed,
    MigrationGlBalance GlBalance,
    bool DryRunPassed);
