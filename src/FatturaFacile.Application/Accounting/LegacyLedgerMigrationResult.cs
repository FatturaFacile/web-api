// <copyright file="LegacyLedgerMigrationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// The outcome of a migration of the legacy desktop general ledger rows into the module journal.
/// </summary>
/// <param name="AccountsCreated">The accounts created in the module chart.</param>
/// <param name="EntriesMigrated">The legacy entries booked in the module journal by this run.</param>
/// <param name="EntriesAlreadyMigrated">The legacy entries found in the module journal from an earlier run.</param>
/// <param name="ReversalsLinked">The reversal links restored between migrated entries.</param>
/// <param name="Problems">The legacy entries that could not be migrated (they stay in the legacy rows and are retried by the next run), each with the reason.</param>
public sealed record LegacyLedgerMigrationResult(
    int AccountsCreated,
    int EntriesMigrated,
    int EntriesAlreadyMigrated,
    int ReversalsLinked,
    IReadOnlyList<string> Problems)
{
    /// <summary>
    /// Gets the result of a run that found nothing to migrate.
    /// </summary>
    public static LegacyLedgerMigrationResult Empty { get; } = new(0, 0, 0, 0, []);

    /// <summary>
    /// Gets a value indicating whether every legacy entry is now in the module journal.
    /// </summary>
    public bool IsComplete => Problems.Count == 0;
}
